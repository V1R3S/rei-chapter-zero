"""Makes a model that somebody else made into one of ours, so everything in the game looks as if one hand made it.

    blender -b --factory-startup --disable-autoexec -P tools/blender/adopt.py -- look <file.glb>           a sheet of every piece in the file, with its name
    blender -b --factory-startup --disable-autoexec -P tools/blender/adopt.py -- make                      every model of tools/blender/adopted.py
    blender -b --factory-startup --disable-autoexec -P tools/blender/adopt.py -- make Well Bus             only these
    blender -b --factory-startup --disable-autoexec -P tools/blender/adopt.py -- tripo [Phone_Box]         Khaled's Tripo models of tools/blender/tripo_list.py, written as Tripo_<name>.fbx

The files of other people have pictures laid on them, and every author paints differently. Ours have none: the color sits in
the points and the material is one of the layers of the world (kit.MAT, drawn by World.shader). So this
  1 takes the shape, in metres, standing on (0, 0, 0)
  2 reads the color of the picture at every point and pulls it towards our palette
  3 decides for every face what it is made of: from the name of its material, or from its color
  4 writes a file like build.py does. Faces that are glass become the part "<name>_glass": they shine as windows.
Nothing in a file is ever run. The originals stay where Khaled put them (new-assets/, not in Git), and
docs/asset-log.csv names the author and the license of every one we use.
"""
import colorsys, importlib.util, math, os, sys
sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import bpy, bmesh
import numpy as np
import kit
from mathutils import Matrix, Vector

OUT = os.environ.get("REI_MODELS_OUT") or os.path.join(kit.ROOT, "game", "Assets", "_Rei", "Art", "Models")  # the variable is only for trying a file out without touching the game
PICTURES = os.path.join(kit.ROOT, "builds", "check", "models")


def clear():
    for group in (bpy.data.objects, bpy.data.meshes, bpy.data.materials, bpy.data.images, bpy.data.armatures, bpy.data.cameras, bpy.data.lights):
        for item in list(group):
            group.remove(item)


def load(path):
    """Everything with a shape in the file, with its place in the world worked out."""
    ext = path.lower().rsplit(".", 1)[-1]
    if ext in ("glb", "gltf"):
        bpy.ops.import_scene.gltf(filepath=path)
    elif ext == "fbx":
        bpy.ops.import_scene.fbx(filepath=path)
    else:
        raise SystemExit("cannot read " + path)
    bpy.context.view_layer.update()
    return [ob for ob in bpy.data.objects if ob.type == "MESH" and len(ob.data.polygons)]


class Picture:
    """The color picture of one material, read once."""
    cache = {}

    def __init__(self, material):
        self.pixels, self.tint, self.glow, self.name = None, (1, 1, 1), 0.0, material.name if material else ""
        if not material or not material.use_nodes:
            if material:
                self.tint = tuple(material.diffuse_color[:3])
            return
        shader = next((n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
        if not shader:
            return
        base = shader.inputs["Base Color"]
        self.tint = tuple(base.default_value[:3])
        image = self.find(base)
        if image:
            self.tint = (1, 1, 1)
            if image.name not in Picture.cache:
                w, h = image.size
                a = np.empty(w * h * 4, dtype=np.float32)
                image.pixels.foreach_get(a)
                Picture.cache[image.name] = a.reshape(h, w, 4)
            self.pixels = Picture.cache[image.name]
        glow = shader.inputs.get("Emission Strength")
        if glow and glow.default_value > 0.5 and max(shader.inputs["Emission Color"].default_value[:3]) > 0.3:
            self.glow = 1.0

    @staticmethod
    def find(socket, depth=0):
        """The picture that feeds a color, also behind a mixer."""
        if not socket.is_linked or depth > 6:
            return None
        node = socket.links[0].from_node
        if node.type == "TEX_IMAGE":
            return node.image
        for inp in node.inputs:
            found = Picture.find(inp, depth + 1)
            if found:
                return found
        return None

    def at(self, uv):
        if self.pixels is None:
            return self.tint
        h, w = self.pixels.shape[:2]
        c = self.pixels[int((uv[1] % 1.0) * (h - 1)), int((uv[0] % 1.0) * (w - 1))]
        return (c[0] * self.tint[0], c[1] * self.tint[1], c[2] * self.tint[2])


# What a face is made of. First the name of its material, then its color.
BY_NAME = [("glass", "glass"), ("window", "glass"), ("roof", "tiles"), ("tile", "tiles"), ("shingle", "tiles"), ("brick", "brick"), ("cobble", "cobble"), ("stone", "stone"), ("rock", "rock"), ("cliff", "rock"),
           ("plank", "wood"), ("wood", "wood"), ("timber", "wood"), ("beam", "wood"), ("bark", "bark"), ("trunk", "bark"), ("leaf", "leaf"), ("leaves", "leaf"), ("foliage", "leaf"), ("grass", "leaf"),
           ("plaster", "plaster"), ("wall", "plaster"), ("metal", "metal"), ("iron", "metal"), ("steel", "metal"), ("chrome", "metal"), ("gold", "metal"), ("brass", "metal"), ("cloth", "cloth"), ("fabric", "cloth"),
           ("canvas", "cloth"), ("rope", "cloth"), ("leather", "leather"), ("paint", "paintmetal"), ("body", "paintmetal"), ("rubber", "plain"), ("tire", "plain"), ("tyre", "plain")]


def by_color(rgb):
    h, s, v = colorsys.rgb_to_hsv(*[min(1, max(0, c)) for c in rgb])
    h *= 360
    if s < 0.16:
        return "stone" if v < 0.72 else "plaster"
    if 70 <= h < 175:
        return "leaf"
    if 175 <= h < 270:
        return "slates" if v < 0.5 else "plain"
    if h < 18 or h >= 330:
        return "tiles" if s > 0.42 else "brick"
    if 18 <= h < 50:
        return "wood" if v < 0.62 or s > 0.5 else "plaster"
    return "thatch" if s > 0.4 else "plaster"


def what(material_name, rgb, rules):
    low = material_name.lower()
    for word, layer in (rules or []):
        if callable(word):
            got = word(material_name, rgb)
            if got:
                return got
        elif word.lower() in low:
            return layer
    for word, layer in BY_NAME:
        if word in low:
            return layer
    return by_color(rgb)


def ours(rgb, layer, pull, dark=1.0):
    """Pulls a color towards the one our palette has for this material, and takes the candy out of it."""
    home = {"wood": "wood2", "stone": "stone", "rock": "rock", "tiles": "roof", "brick": "brick", "plaster": "wall", "leaf": "tree", "bark": "wood", "metal": "metal", "cloth": "cloth", "thatch": "hay",
            "slates": "slate", "cobble": "path", "leather": "leather"}.get(layer)
    h, s, v = colorsys.rgb_to_hsv(*[min(1, max(0, c)) for c in rgb])
    r, g, b = colorsys.hsv_to_rgb(h, s * 0.82, v * dark)
    if home and pull > 0:
        t = kit.rgb(home)
        luma, home_luma = 0.3 * r + 0.55 * g + 0.15 * b, 0.3 * t[0] + 0.55 * t[1] + 0.15 * t[2]
        k = pull
        # The palette says the color, the model keeps its own light and dark.
        shade = min(1.8, max(0.35, luma / max(home_luma, 0.05)))
        r, g, b = r + (t[0] * shade - r) * k, g + (t[1] * shade - g) * k, b + (t[2] * shade - b) * k
    return (min(1, max(0, r)), min(1, max(0, g)), min(1, max(0, b)))


def adopt(name, obs, height=None, fit=None, yaw=0.0, rules=None, pull=0.45, dark=1.0, tris=None, cut=0.55, smooth=None, glass=True, glow=None, flip=False):
    """obs: the pieces to take. height: metres it should be tall (it keeps its shape), or fit: (wide, tall, deep) and it is pressed into that box.
    yaw: degrees it is turned, so that its front looks along -z like every model of ours (towards the player who comes).
    rules: [(word in the name of a material, layer), ...] or a function (material name, color) -> layer, before the usual guess.
    pull: how far its colors go towards our palette (0 to 1). tris: the most triangles it may keep. cut: the longest edge in metres, so the color has points to live on.
    glow: a function (material name, color) -> True for what shines by itself."""
    bm = bmesh.new()
    col, uvl, pic_of = bm.loops.layers.color.new("Col"), bm.loops.layers.uv.new("UV"), bm.faces.layers.int.new("pic")
    pics = []
    for ob in obs:
        mesh = ob.data
        own = bmesh.new()
        own.from_mesh(mesh)
        own.transform(ob.matrix_world)
        if ob.matrix_world.determinant() < 0:
            bmesh.ops.reverse_faces(own, faces=own.faces)
        uv = own.loops.layers.uv.active
        slot = {i: len(pics) + i for i in range(max(1, len(mesh.materials)))}
        pics += [Picture(m) for m in (mesh.materials if len(mesh.materials) else [None])]
        place = {v: bm.verts.new(v.co) for v in own.verts}
        for f in own.faces:
            try:
                g = bm.faces.new([place[v] for v in f.verts])
            except ValueError:
                continue
            g.smooth, g[pic_of] = f.smooth, slot.get(f.material_index, len(pics) - 1)
            for a, b in zip(g.loops, f.loops):
                a[uvl].uv = b[uv].uv if uv else (0, 0)
        own.free()
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)

    # ---- size and place: it stands on (0, 0, 0), in metres. Blender: z is up, and our front is +y here (kit.V turns it for Unity).
    lo = Vector([min(v.co[i] for v in bm.verts) for i in range(3)])
    hi = Vector([max(v.co[i] for v in bm.verts) for i in range(3)])
    bm.transform(Matrix.Translation(-Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z))))
    bm.transform(Matrix.Rotation(math.radians(yaw), 4, "Z"))
    lo = Vector([min(v.co[i] for v in bm.verts) for i in range(3)])
    hi = Vector([max(v.co[i] for v in bm.verts) for i in range(3)])
    size = hi - lo
    if fit:
        bm.transform(Matrix.Diagonal((fit[0] / size.x, fit[2] / size.y, fit[1] / size.z, 1)))
    elif height:
        bm.transform(Matrix.Scale(height / size.z, 4))
    if flip:
        bm.transform(Matrix.Diagonal((-1, 1, 1, 1)))
        bmesh.ops.reverse_faces(bm, faces=bm.faces)

    # ---- not more triangles than it may have
    bmesh.ops.triangulate(bm, faces=bm.faces)
    if tris and len(bm.faces) > tris:
        mesh = bpy.data.meshes.new("tmp")
        bm.to_mesh(mesh)
        ob = bpy.data.objects.new("tmp", mesh)
        bpy.context.scene.collection.objects.link(ob)
        mod = ob.modifiers.new("less", "DECIMATE")
        mod.ratio, mod.delimit = tris / len(bm.faces), {"UV", "MATERIAL"}
        deps = bpy.context.evaluated_depsgraph_get()
        less = bpy.data.meshes.new_from_object(ob.evaluated_get(deps))
        keep_pic = [f[pic_of] for f in bm.faces]
        bm.free()
        bm = bmesh.new()
        bm.from_mesh(less)
        col, uvl = bm.loops.layers.color.get("Col") or bm.loops.layers.color.new("Col"), bm.loops.layers.uv.active
        pic_of = bm.faces.layers.int.get("pic") or bm.faces.layers.int.new("pic")
        bpy.data.objects.remove(ob)
    # ---- points for the color to live on
    for _ in range(3):
        long = [e for e in bm.edges if e.calc_length() > cut]
        if not long:
            break
        bmesh.ops.subdivide_edges(bm, edges=long, cuts=1, use_grid_fill=True)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])

    # ---- color and material
    matl = bm.loops.layers.uv.new("Mat")
    kinds, shines = {}, []
    for f in bm.faces:
        pic = pics[min(f[pic_of], len(pics) - 1)]
        seen = [pic.at(l[uvl].uv) for l in f.loops]
        mean = tuple(sum(c[i] for c in seen) / len(seen) for i in range(3))
        layer = what(pic.name, mean, rules)
        shine = pic.glow > 0 or (glow(pic.name, mean) if glow else False)
        is_glass = layer == "glass"
        kinds[layer] = kinds.get(layer, 0) + 1
        for l, c in zip(f.loops, seen):
            c = ours(c, layer, 0 if is_glass or shine else pull, dark)
            l[col] = (c[0], c[1], c[2], 1.0 if shine else 0.0)
            l[matl].uv = (kit.MAT["plain" if is_glass or shine else layer], 0)
        if is_glass and glass:
            shines.append(f)
    if smooth is not None:
        for f in bm.faces:
            f.smooth = smooth

    made = []
    if shines:
        pane = bmesh.new()
        pcol, pmat = pane.loops.layers.color.new("Col"), pane.loops.layers.uv.new("Mat")
        put = {}
        for f in shines:
            g = pane.faces.new([put.setdefault(v, pane.verts.new(v.co)) for v in f.verts])
            for a, b in zip(g.loops, f.loops):
                a[pcol], a[pmat].uv = b[col], b[matl].uv
        bmesh.ops.delete(bm, geom=shines, context="FACES")
        mesh = bpy.data.meshes.new(name + "_glass")
        pane.to_mesh(mesh)
        pane.free()
        made.append(bpy.data.objects.new(name + "_glass", mesh))
    bm.loops.layers.uv.remove(uvl)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    count = len(bm.faces)
    bm.free()
    made.insert(0, bpy.data.objects.new(name, mesh))
    for ob in made:
        bpy.context.scene.collection.objects.link(ob)
    lo = [min(v.co[i] for v in mesh.vertices) for i in range(3)]
    hi = [max(v.co[i] for v in mesh.vertices) for i in range(3)]
    print(f"MODEL {name}: {count} triangles, {hi[0] - lo[0]:.2f} wide, {hi[2] - lo[2]:.2f} tall, {hi[1] - lo[1]:.2f} deep, made of {dict(sorted(kinds.items(), key=lambda k: -k[1]))}")
    return made


def export(name, obs):
    os.makedirs(OUT, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for ob in obs:
        ob.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name + ".fbx"), use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
                             apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="OFF",
                             use_mesh_modifiers=False, bake_anim=False, colors_type="SRGB", add_leaf_bones=False, path_mode="STRIP")


def studio():
    s = bpy.context.scene
    s.render.engine = "BLENDER_EEVEE"
    s.render.resolution_x, s.render.resolution_y = 640, 520
    s.view_settings.view_transform = "Standard"
    s.eevee.taa_render_samples = 8
    w = bpy.data.worlds.new("Room")
    s.world = w
    w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.20, 0.30, 0.34, 1)
    w.node_tree.nodes["Background"].inputs[1].default_value = 1.4
    m = bpy.data.materials.new("Paint")
    m.use_nodes = True
    t = m.node_tree
    c = t.nodes.new("ShaderNodeVertexColor")
    c.layer_name = "Col"
    b = t.nodes["Principled BSDF"]
    b.inputs["Roughness"].default_value = 0.9
    t.links.new(c.outputs["Color"], b.inputs["Base Color"])
    t.links.new(c.outputs["Color"], b.inputs["Emission Color"])
    t.links.new(c.outputs["Alpha"], b.inputs["Emission Strength"])
    return m


def shoot(obs, file, view=(35, 18), paint=None, label=None):
    pts = [ob.matrix_world @ Vector(c) for ob in obs for c in ob.bound_box]
    lo = Vector([min(p[i] for p in pts) for i in range(3)])
    hi = Vector([max(p[i] for p in pts) for i in range(3)])
    mid, size = (lo + hi) / 2, max((hi - lo).length, 0.01)
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy = 3.0
    yaw, pitch = math.radians(view[0]), math.radians(view[1])
    sun.rotation_euler = Vector((-math.sin(yaw + 0.9), -math.cos(yaw + 0.9), -0.95)).to_track_quat("-Z", "Y").to_euler()
    cam = bpy.data.objects.new("Eye", bpy.data.cameras.new("Eye"))
    cam.data.lens, cam.data.clip_end, cam.data.clip_start = 60, size * 20, size * 0.01
    way = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), math.sin(pitch)))
    cam.location = mid + way * size * 2.0
    cam.rotation_euler = (mid - cam.location).to_track_quat("-Z", "Y").to_euler()
    for ob in (sun, cam):
        bpy.context.scene.collection.objects.link(ob)
    if paint:
        for ob in obs:
            ob.data.materials.clear()
            ob.data.materials.append(paint)
    bpy.context.scene.camera = cam
    hidden = [ob for ob in bpy.data.objects if ob.type == "MESH" and ob not in obs]
    for ob in hidden:
        ob.hide_render = True
    bpy.context.scene.render.filepath = file
    bpy.ops.render.render(write_still=True)
    for ob in hidden:
        ob.hide_render = False
    for ob in (sun, cam):
        bpy.data.objects.remove(ob)


def sheet(files, cols, out):
    pics = []
    for f in files:
        im = bpy.data.images.load(f)
        w, h = im.size
        a = np.empty(w * h * 4, dtype=np.float32)
        im.pixels.foreach_get(a)
        pics.append(a.reshape(h, w, 4)[::2, ::2])
        bpy.data.images.remove(im)
        os.remove(f)
    h, w = pics[0].shape[:2]
    rows = math.ceil(len(pics) / cols)
    full = np.zeros((rows * h, cols * w, 4), dtype=np.float32)
    full[..., 3] = 1
    for i, p in enumerate(pics):
        r, c = divmod(i, cols)
        full[(rows - 1 - r) * h:(rows - r) * h, c * w:(c + 1) * w] = p
    im = bpy.data.images.new("sheet", cols * w, rows * h)
    im.pixels.foreach_set(full.ravel())
    im.filepath_raw, im.file_format = out, "PNG"
    im.save()
    print("PICTURE", out)


def groups(obs):
    """The pieces of a pack: everything that hangs under the same top thing belongs together."""
    def top(ob):
        while ob.parent and ob.parent.parent:
            ob = ob.parent
        return ob
    found = {}
    for ob in obs:
        found.setdefault(top(ob).name, []).append(ob)
    return found


def look(path):
    clear()
    obs = load(path)
    studio()
    os.makedirs(PICTURES, exist_ok=True)
    files, names = [], []
    found = groups(obs)
    for i, (name, part) in enumerate(sorted(found.items())):
        if i >= 48:
            break
        pts = [ob.matrix_world @ Vector(c) for ob in part for c in ob.bound_box]
        size = [max(p[k] for p in pts) - min(p[k] for p in pts) for k in range(3)]
        tris = sum(len(p.vertices) - 2 for ob in part for p in ob.data.polygons)
        mats = sorted({m.name for ob in part for m in ob.data.materials if m})
        print(f"PIECE {i:02d} {name}: {len(part)} meshes, {tris} triangles, {size[0]:.2f} x {size[1]:.2f} x {size[2]:.2f} (z is up), materials {mats[:6]}")
        f = os.path.join(PICTURES, f"_look-{i:02d}.png")
        shoot(part, f)
        files.append(f)
    sheet(files, min(6, len(files)), os.path.join(PICTURES, "look-" + os.path.basename(path).rsplit(".", 1)[0][:40] + ".png"))


def make(only, which="adopted"):
    """which: the list to read. "adopted" (models of other makers) or "tripo_list" (Khaled's Tripo models, written as Tripo_<name>.fbx)."""
    spec = importlib.util.spec_from_file_location(which, os.path.join(HERE, which + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    files, before = [], getattr(module, "BEFORE", "")
    for name, entry in module.MODELS.items():
        if only and not any(name.startswith(o) for o in only):
            continue
        path = os.path.join(kit.ROOT, entry["file"])
        if not os.path.exists(path):
            print(f"SKIPPED {name}: {entry['file']} is not on this computer")
            continue
        clear()
        paint = studio()
        obs = load(path)
        take = entry.get("take")
        if take:
            found = groups(obs)
            obs = [ob for key, part in found.items() if any(t.lower() in key.lower() for t in take) for ob in part] or [ob for ob in obs if any(t.lower() in ob.name.lower() for t in take)]
        drop = entry.get("drop")
        if drop:
            obs = [ob for ob in obs if not any(d.lower() in ob.name.lower() for d in drop)]
        if not obs:
            print(f"SKIPPED {name}: no piece named {take}")
            continue
        made = adopt(name, obs, **{k: v for k, v in entry.items() if k not in ("file", "take", "drop", "by", "license", "page", "views", "link", "plan")})
        export(before + name, made)
        for i, view in enumerate(entry.get("views", [(215, 16), (35, 16)])):
            f = os.path.join(PICTURES, f"_{name}-{i}.png")
            shoot(made, f, view, paint)
            files.append(f)
    if files:
        sheet(files, 4 if len(files) > 4 else len(files), os.path.join(PICTURES, which.split("_")[0] + ("-" + only[0] if only else "") + ".png"))


args = sys.argv[sys.argv.index("--") + 1:]
if args[0] == "look":
    look(os.path.abspath(args[1]))
elif args[0] == "tripo":
    make(args[1:], "tripo_list")
else:
    make(args[1:])
