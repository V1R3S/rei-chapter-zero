"""Brings a model that Khaled made with Tripo 3D into the game, with everything Tripo sculpted and painted on it.

    blender -b --factory-startup --disable-autoexec -P tools/blender/tripo.py -- Phone_Box      one model of tripo_list.py
    blender -b --factory-startup --disable-autoexec -P tools/blender/tripo.py                   every model whose file is there

Tripo gives millions of triangles and a huge picture (the telephone box: 5 million triangles, 167 MB). The game can afford a few
thousand triangles and a picture of 1024 points. Throwing triangles away alone would smear the picture and lose every dent. So this
  1 reads tripo/<Name>/original.glb (nothing in a file is ever run)
  2 makes it as big as the entry says, standing on (0, 0, 0)
  3 makes a low copy: few triangles, and a new, tidy unwrapping
  4 bakes from the high model onto the low copy: the color Tripo painted, and its dents and boards as a picture of bumps
  5 writes game/Assets/_Rei/Art/Models/Tripo_<Name>.fbx and Art/Tripo/Tripo_<Name>_Color.png and _Normal.png,
    and two pictures of the result in builds/check/models/ to look at before it goes into the world
In the world tools/world/Art.cs then shows it in place of our stand-in <Name>.fbx, and Foreign.cs gives it its paint (TripoPaints).
REI_TRIPO_OUT=<folder> writes everything into that folder instead: for trying a file out without touching the game.
"""
import importlib.util, math, os, sys, time
sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
import bpy
import numpy as np
from mathutils import Matrix, Vector

MODELS = os.path.join(ROOT, "game", "Assets", "_Rei", "Art", "Models")
PICTURES = os.path.join(ROOT, "game", "Assets", "_Rei", "Art", "Tripo")
LOOK = os.path.join(ROOT, "builds", "check", "models")
if os.environ.get("REI_TRIPO_OUT"):
    MODELS = PICTURES = LOOK = os.environ["REI_TRIPO_OUT"]


def clear():
    for group in (bpy.data.objects, bpy.data.meshes, bpy.data.materials, bpy.data.images, bpy.data.cameras, bpy.data.lights):
        for item in list(group):
            group.remove(item)


def color_picture(material):
    """The picture that feeds the color of a material, also through a few nodes in between."""
    shader = next((n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None) if material and material.use_nodes else None

    def find(socket, depth=0):
        if not socket.is_linked or depth > 6:
            return None
        node = socket.links[0].from_node
        if node.type == "TEX_IMAGE":
            return node
        for inp in node.inputs:
            got = find(inp, depth + 1)
            if got:
                return got
        return None
    return (shader, find(shader.inputs["Base Color"])) if shader else (None, None)


def only(ob):
    bpy.ops.object.select_all(action="DESELECT")
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob


def bake(high, low, kind, size, reach):
    """One picture of the high model, as the low model sees it. kind: "EMIT" (its color) or "NORMAL" (its bumps)."""
    image = bpy.data.images.new("bake_" + kind, size, size, alpha=False, float_buffer=False)
    image.colorspace_settings.name = "sRGB" if kind == "EMIT" else "Non-Color"
    mat = low.data.materials[0]
    node = mat.node_tree.nodes.get("target") or mat.node_tree.nodes.new("ShaderNodeTexImage")
    node.name, node.image = "target", image
    mat.node_tree.nodes.active = node
    bpy.ops.object.select_all(action="DESELECT")
    high.select_set(True)
    low.select_set(True)
    bpy.context.view_layer.objects.active = low
    b = bpy.context.scene.render.bake
    b.use_selected_to_active, b.cage_extrusion, b.max_ray_distance, b.margin = True, reach, reach * 2.5, 12
    if kind == "NORMAL":
        b.normal_space = "TANGENT"
    start = time.time()
    bpy.ops.object.bake(type=kind)
    print("BAKED %s in %.0f s" % (kind, time.time() - start), flush=True)
    return image


def write(image, path, change=None):
    if change:
        w, h = image.size
        a = np.array(image.pixels[:], dtype=np.float32).reshape(h, w, 4)
        a[..., :3] = np.clip(change(a[..., :3]), 0, 1)
        image.pixels = a.ravel()
    os.makedirs(os.path.dirname(path), exist_ok=True)
    image.filepath_raw, image.file_format = path, "PNG"
    image.save()


def look(low, color, name):
    """Two pictures of what the game will get: the low model with its baked color, from the front and from behind."""
    mat = low.data.materials[0]
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    tex = nodes.new("ShaderNodeTexImage")
    tex.image = color
    links.new(tex.outputs["Color"], shader.inputs["Base Color"])
    shader.inputs["Roughness"].default_value = 0.8
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE_NEXT" if "BLENDER_EEVEE_NEXT" in [e.identifier for e in type(scene.render).bl_rna.properties["engine"].enum_items] else "BLENDER_EEVEE"
    scene.render.resolution_x = scene.render.resolution_y = 720
    world = bpy.data.worlds.new("w")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.55, 0.62, 0.66, 1)
    world.node_tree.nodes["Background"].inputs[1].default_value = 1.2
    scene.world = world
    sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN"))
    sun.data.energy, sun.rotation_euler = 2.5, (math.radians(50), 0, math.radians(30))
    scene.collection.objects.link(sun)
    cam = bpy.data.objects.new("eye", bpy.data.cameras.new("eye"))
    scene.collection.objects.link(cam)
    scene.camera = cam
    tall = max(v.co.z for v in low.data.vertices)
    files = []
    for i, turn in enumerate((25, 205)):
        a = math.radians(turn)
        cam.location = Vector((math.sin(a), -math.cos(a), 0.25)) * tall * 2.4 + Vector((0, 0, tall * 0.5))
        cam.rotation_euler = (Vector((0, 0, tall * 0.5)) - cam.location).to_track_quat("-Z", "Y").to_euler()
        scene.render.filepath = os.path.join(LOOK, "tripo-%s-%d.png" % (name, i))
        bpy.ops.render.render(write_still=True)
        files.append(scene.render.filepath)
    return files


def make(name, entry):
    path = os.path.join(ROOT, entry["file"])
    if not os.path.exists(path):
        print("SKIPPED %s: %s is not on this computer" % (name, entry["file"]))
        return
    clear()
    start = time.time()
    bpy.ops.import_scene.gltf(filepath=path)
    meshes = [o for o in bpy.data.objects if o.type == "MESH" and len(o.data.polygons)]
    for o in meshes:
        o.data.transform(o.matrix_world)
        o.parent, o.matrix_world = None, Matrix.Identity(4)
    only(meshes[0])
    for o in meshes:
        o.select_set(True)
    if len(meshes) > 1:
        bpy.ops.object.join()
    high = bpy.context.view_layer.objects.active
    count = len(high.data.polygons)
    print("READ %s: %d faces, %d materials, in %.0f s" % (name, count, len(high.data.materials), time.time() - start), flush=True)
    # as big as the entry says, turned as it says, standing on the ground in its own middle
    if entry.get("lies"):  # it lies on its back in the game: its face looks up, its head points away
        high.data.transform(Matrix.Rotation(math.radians(-90), 4, "X"))
    high.data.transform(Matrix.Rotation(math.radians(entry.get("yaw", 0)), 4, "Z"))
    co = np.empty(len(high.data.vertices) * 3, dtype=np.float32)
    high.data.vertices.foreach_get("co", co)
    co = co.reshape(-1, 3)
    lo, hi = co.min(0), co.max(0)
    scale = entry["tall"] / (hi[2] - lo[2])
    high.data.transform(Matrix.Scale(scale, 4) @ Matrix.Translation((-(lo[0] + hi[0]) / 2, -(lo[1] + hi[1]) / 2, -lo[2] - entry.get("sink", 0) / scale)))  # sink: metres it stands in the ground
    # the low copy
    only(high)
    bpy.ops.object.duplicate()
    low = bpy.context.view_layer.objects.active
    low.name = low.data.name = "Tripo_" + name
    start = time.time()
    # A file from Tripo has every point once for each seam of its picture. Left like that, the triangles on both sides of a seam
    # do not know each other and nothing can be taken away there: 5 million triangles only went down to 470 000. So the points are joined first.
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.mesh.remove_doubles(threshold=entry["tall"] * 0.00002)
    bpy.ops.object.mode_set(mode="OBJECT")
    if low.data.has_custom_normals:
        bpy.ops.mesh.customdata_custom_splitnormals_clear()
    joined = sum(len(p.vertices) - 2 for p in low.data.polygons)
    mod = low.modifiers.new("fewer", "DECIMATE")
    mod.ratio = min(1.0, entry["tris"] / max(1, joined))
    bpy.ops.object.modifier_apply(modifier=mod.name)
    low.data.materials.clear()
    for layer in list(low.data.uv_layers):
        low.data.uv_layers.remove(layer)
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.mesh.delete_loose()
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.mesh.normals_make_consistent(inside=False)
    bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=0.012)
    bpy.ops.object.mode_set(mode="OBJECT")
    bpy.ops.object.shade_smooth()
    paint = bpy.data.materials.new("Tripo_" + name)
    paint.use_nodes = True
    low.data.materials.append(paint)
    print("LOW %s: %d triangles in %.0f s" % (name, sum(len(p.vertices) - 2 for p in low.data.polygons), time.time() - start), flush=True)
    # bake: first the bumps (with Tripo's own materials), then the color (every material only shines in its color, so no light gets into the picture)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.samples, scene.cycles.device = 2, "CPU"
    size, reach = entry.get("texture", 1024), entry.get("reach", 0.02) * entry["tall"]
    bumps = bake(high, low, "NORMAL", size, reach)
    for mat in high.data.materials:
        shader, tex = color_picture(mat)
        if not shader:
            continue
        nodes, links = mat.node_tree.nodes, mat.node_tree.links
        glow = nodes.new("ShaderNodeEmission")
        if tex:
            links.new(tex.outputs["Color"], glow.inputs["Color"])
        else:
            glow.inputs["Color"].default_value = shader.inputs["Base Color"].default_value
        links.new(glow.outputs["Emission"], next(n for n in nodes if n.type == "OUTPUT_MATERIAL").inputs["Surface"])
    color = bake(high, low, "EMIT", size, reach)
    write(color, os.path.join(PICTURES, "Tripo_%s_Color.png" % name), entry.get("recolor"))
    write(bumps, os.path.join(PICTURES, "Tripo_%s_Normal.png" % name))
    bpy.data.objects.remove(high)
    os.makedirs(MODELS, exist_ok=True)
    only(low)
    bpy.ops.export_scene.fbx(filepath=os.path.join(MODELS, "Tripo_%s.fbx" % name), use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
                             apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="OFF",
                             use_mesh_modifiers=False, bake_anim=False, add_leaf_bones=False, path_mode="STRIP")
    co = np.array([v.co[:] for v in low.data.vertices])
    print("TRIPO %s: %d triangles, %.2f x %.2f x %.2f m (x, y, tall), pictures %d" % (name, sum(len(p.vertices) - 2 for p in low.data.polygons), *(co.max(0) - co.min(0)), size))
    print("LOOK AT " + ", ".join(look(low, color, name)))


spec = importlib.util.spec_from_file_location("tripo_list", os.path.join(HERE, "tripo_list.py"))
listed = importlib.util.module_from_spec(spec)
spec.loader.exec_module(listed)
wanted = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
for name, entry in listed.MODELS.items():
    if name in wanted or not wanted and name not in getattr(listed, "HELD", []):
        make(name, entry)
