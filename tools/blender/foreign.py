"""Brings a model that somebody else made into the game, with the pictures its maker painted on it.

    blender -b --factory-startup --disable-autoexec -P tools/blender/foreign.py                 every model of foreign_list.py
    blender -b --factory-startup --disable-autoexec -P tools/blender/foreign.py -- Well Stall   only these

Khaled's rule of 2026-12-24: take the best-looking model, whoever made it, and credit it properly. Our own models have no pictures:
their color sits in the points and World.shader lays a material on them. A model from here keeps its own color picture and its
bumps, and World.shader (_Textured) lays our wetness, moss, lamps and mist over it, so it sits in the same night as everything else.

What this does with one entry of foreign_list.py:
  1 reads the shape (nothing in a file is ever run), only the pieces the entry picks
  2 makes it as big as the entry says, standing on (0, 0, 0)
  3 makes one piece for each material, with fewer triangles if the entry asks for it. "sheet" in the entry: a model with many
    materials and many pictures gets one new picture, onto which all of them are painted again (one material, one draw)
  4 writes game/Assets/_Rei/Art/Models/<Name>.fbx and, for each material, Art/Foreign/<Piece>_Color.png and <Piece>_Normal.png
The originals stay in new-assets/ (not in Git). docs/asset-log.csv, the credits in the game and LICENSE-ASSETS.md name every maker.
"""
import importlib.util, math, os, sys
sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
import bpy
import numpy as np
from mathutils import Matrix, Vector

MODELS = os.path.join(ROOT, "game", "Assets", "_Rei", "Art", "Models")
PICTURES = os.path.join(ROOT, "game", "Assets", "_Rei", "Art", "Foreign")
SOURCES = os.path.join(ROOT, "new-assets")
if os.environ.get("REI_FOREIGN_OUT"):  # try a model in an own folder before it enters the project
    MODELS = PICTURES = os.environ["REI_FOREIGN_OUT"]


def clear():
    for group in (bpy.data.objects, bpy.data.meshes, bpy.data.materials, bpy.data.images, bpy.data.armatures, bpy.data.cameras, bpy.data.lights):
        for item in list(group):
            group.remove(item)


def picture(material, socket):
    """The picture that feeds one input of a material, also through a few nodes in between."""
    if not material or not material.use_nodes:
        return None
    shader = next((n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
    if not shader:
        return None
    seen, todo = set(), [l.from_node for l in shader.inputs[socket].links]
    while todo:
        node = todo.pop()
        if node in seen:
            continue
        seen.add(node)
        if node.type == "TEX_IMAGE" and node.image:
            return node.image
        for inp in node.inputs:
            todo += [l.from_node for l in inp.links]
    return None


def save(image, path, size, change=None, flat=None):
    """A picture at the size we can afford. change: a function on its colors (numbers from 0 to 1) before it is written."""
    if image is None:
        if flat is None:
            return False
        image = bpy.data.images.new("flat", 4, 4, alpha=True)
        image.pixels = list(flat) * 16
    else:
        image = image.copy()
        w, h = image.size
        if max(w, h) > size:
            image.scale(max(1, round(w * size / max(w, h))), max(1, round(h * size / max(w, h))))
    if change:
        w, h = image.size
        a = np.array(image.pixels[:], dtype=np.float32).reshape(h, w, 4)
        a[..., :3] = np.clip(change(a[..., :3]), 0, 1)
        image.pixels = a.ravel()
    os.makedirs(os.path.dirname(path), exist_ok=True)
    image.filepath_raw, image.file_format = path, "PNG"
    image.save()
    return True


def one_sheet(whole, size, name, gap=0.006):
    """Many materials with many pictures become one: the colors and the bumps are painted again onto one new sheet.
    The makers' layout stays the one their pictures are read through, a new layout is the one that is painted on."""
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device, scene.cycles.samples = "CPU", 1
    me = whole.data
    if not me.uv_layers:
        me.uv_layers.new(name="theirs")
    me.uv_layers[0].active_render = True
    new = me.uv_layers.new(name="sheet")
    me.uv_layers.active = new
    bpy.ops.object.select_all(action="DESELECT")
    whole.select_set(True)
    bpy.context.view_layer.objects.active = whole
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=gap,  # "gap" in the entry: room between the pieces on the sheet. Too little, and far away a pale piece bleeds into its dark neighbour as a bright line
                              area_weight=0.0, correct_aspect=True, scale_to_bounds=False)
    bpy.ops.object.mode_set(mode="OBJECT")
    made = {}
    for kind in ("color", "normal"):
        target = bpy.data.images.new("%s_%s" % (name, kind), size, size, alpha=False)
        if kind == "normal":
            target.colorspace_settings.name = "Non-Color"
        for mat in me.materials:
            if not mat:
                continue
            mat.use_nodes = True
            nodes = mat.node_tree.nodes
            shader = next((n for n in nodes if n.type == "BSDF_PRINCIPLED"), None)
            if shader and kind == "color":  # metal has no color of its own for the painter: paint it as if it were not metal
                for link in list(shader.inputs["Metallic"].links):
                    mat.node_tree.links.remove(link)
                shader.inputs["Metallic"].default_value = 0.0
            node = nodes.get("sheet") or nodes.new("ShaderNodeTexImage")
            node.name, node.image = "sheet", target
            for n in nodes:
                n.select = False
            node.select, nodes.active = True, node
        if kind == "color":
            bpy.ops.object.bake(type="DIFFUSE", pass_filter={"COLOR"}, margin=24, use_clear=True)  # a wide rim around every piece: with a narrow one the dark outside crept into the seams as thin lines
        else:
            bpy.ops.object.bake(type="NORMAL", normal_space="TANGENT", margin=24, use_clear=True)
        path = os.path.join(bpy.app.tempdir, "%s_%s.png" % (name, kind))
        target.filepath_raw, target.file_format = path, "PNG"
        target.save()
        made[kind] = bpy.data.images.load(path)
    made["normal"].colorspace_settings.name = "Non-Color"
    # one new material that reads the sheet, and only the new layout
    while len(me.uv_layers) > 1:
        me.uv_layers.remove(me.uv_layers[0])
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    color = nodes.new("ShaderNodeTexImage")
    color.image = made["color"]
    links.new(color.outputs["Color"], shader.inputs["Base Color"])
    bump, to_normal = nodes.new("ShaderNodeTexImage"), nodes.new("ShaderNodeNormalMap")
    bump.image = made["normal"]
    links.new(bump.outputs["Color"], to_normal.inputs["Color"])
    links.new(to_normal.outputs["Normal"], shader.inputs["Normal"])
    me.materials.clear()
    me.materials.append(mat)
    for poly in me.polygons:
        poly.material_index = 0


WRITTEN = set()


def make(entry):
    clear()
    path = os.path.join(SOURCES, entry["file"]) if not os.path.isabs(entry["file"]) else entry["file"]
    ext = path.lower().rsplit(".", 1)[-1]
    if ext in ("glb", "gltf"):
        bpy.ops.import_scene.gltf(filepath=path)
    elif ext == "fbx":
        bpy.ops.import_scene.fbx(filepath=path)
    else:
        raise ValueError("cannot read " + path)
    pick = entry.get("pick")
    meshes = [o for o in bpy.data.objects if o.type == "MESH" and (pick is None or pick(o))]
    if not meshes:
        raise ValueError(entry["name"] + ": no piece was picked. Names in the file: " + ", ".join(o.name for o in bpy.data.objects if o.type == "MESH")[:600])
    bpy.ops.object.select_all(action="DESELECT")
    for o in meshes:
        o.data = o.data.copy()
        o.data.transform(o.matrix_world)
        o.parent = None
        o.matrix_world = Matrix.Identity(4)
        o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    whole = bpy.context.view_layer.objects.active
    # as big as the entry says, turned as it says, standing on the ground in its own middle
    turn = Matrix.Rotation(math.radians(entry.get("yaw", 0)), 4, "Z") @ Matrix.Rotation(math.radians(entry.get("tip", 0)), 4, "X")
    whole.data.transform(turn)
    pts = np.array([v.co[:] for v in whole.data.vertices], dtype=np.float64)
    lo, hi = pts.min(0), pts.max(0)
    size = hi - lo
    scale = entry["tall"] / size[2] if "tall" in entry else entry["wide"] / max(size[0], size[1])
    stretch = entry.get("stretch", (1, 1, 1))
    middle = ((lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, lo[2] + entry.get("sunk", 0) * size[2])
    whole.data.transform(Matrix.Diagonal((scale * stretch[0], scale * stretch[1], scale * stretch[2], 1)) @ Matrix.Translation((-middle[0], -middle[1], -middle[2])))
    if entry.get("no_floor"):  # a model that stands on its own little plate of ground: the plate goes
        import bmesh
        bm = bmesh.new()
        bm.from_mesh(whole.data)
        top = entry["no_floor"] * entry.get("tall", 1.0)
        gone = [f for f in bm.faces if all(v.co.z < top for v in f.verts)]
        bmesh.ops.delete(bm, geom=gone, context="FACES")
        bm.to_mesh(whole.data)
        bm.free()
    if entry.get("tris"):
        now = sum(len(p.vertices) - 2 for p in whole.data.polygons)
        if now > entry["tris"]:
            mod = whole.modifiers.new("fewer", "DECIMATE")
            mod.ratio = entry["tris"] / now
            bpy.ops.object.modifier_apply(modifier=mod.name)
    if entry.get("sheet"):
        one_sheet(whole, entry["sheet"], entry["name"], entry.get("gap", 0.006))
    # one piece for each material that has faces
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.mesh.separate(type="MATERIAL")
    bpy.ops.object.mode_set(mode="OBJECT")
    pieces = sorted([o for o in bpy.context.selected_objects if o.type == "MESH" and len(o.data.polygons)], key=lambda o: -len(o.data.polygons))
    made, size_px = [], entry.get("texture", 1024)
    for i, piece in enumerate(pieces):
        name = entry["name"] if i == 0 else "%s_%d" % (entry["name"], i + 1)
        piece.name = piece.data.name = name
        shared = entry.get("pictures")  # several models with one picture: it is written once, under this name
        if shared:
            name = shared if i == 0 else "%s_%d" % (shared, i + 1)
        used = piece.data.materials[piece.data.polygons[0].material_index] if piece.data.materials else None
        color = picture(used, "Base Color")
        base = tuple(next((n for n in used.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None).inputs["Base Color"].default_value) if used and used.use_nodes and any(n.type == "BSDF_PRINCIPLED" for n in used.node_tree.nodes) else (0.5, 0.5, 0.5, 1)
        if not (shared and name in WRITTEN):
            save(color, os.path.join(PICTURES, name + "_Color.png"), size_px, entry.get("recolor"), flat=base)
            save(picture(used, "Normal"), os.path.join(PICTURES, name + "_Normal.png"), size_px, flat=(0.5, 0.5, 1.0, 1.0))
            WRITTEN.add(name)
        made.append((piece.name, sum(len(p.vertices) - 2 for p in piece.data.polygons), used.name if used else "-", bool(color)))
    os.makedirs(MODELS, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for piece in pieces:
        piece.select_set(True)
    bpy.context.view_layer.objects.active = pieces[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(MODELS, entry["name"] + ".fbx"), use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
                             apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="OFF",
                             use_mesh_modifiers=False, bake_anim=False, add_leaf_bones=False, path_mode="STRIP")
    box = np.array([v.co[:] for p in pieces for v in p.data.vertices])
    print("FOREIGN %s: %s | %.2f x %.2f x %.2f m (x, y, tall)" % (entry["name"], ", ".join("%s %d tris from %s%s" % (n, t, m, "" if c else " (no picture)") for n, t, m, c in made), *(box.max(0) - box.min(0))))


spec = importlib.util.spec_from_file_location("foreign_list", os.path.join(HERE, "foreign_list.py"))
listed = importlib.util.module_from_spec(spec)
spec.loader.exec_module(listed)
wanted = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
for entry in listed.FOREIGN:
    if not wanted or entry["name"].replace("Foreign_", "") in wanted or entry["name"] in wanted:
        make(entry)
