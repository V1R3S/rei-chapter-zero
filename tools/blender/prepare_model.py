"""Prepare one 3D model for the game: right size, pivot at the feet, few triangles, and only our own colors.

Look first (prints the color groups and saves a picture with one strong color per group):
  blender --background --python tools/blender/prepare_model.py -- look art/models/raw/house-a.glb

Then build (say which group gets which color of the palette):
  blender --background --python tools/blender/prepare_model.py -- build art/models/raw/house-a.glb art/models/ready/house-a.fbx --map "0=wall,1=roof,2=wood,3=accent" --height 5.9 --tris 2500

After a color change in art/palette.json, write the palette picture again:
  blender --background --python tools/blender/prepare_model.py -- palette

The colors come from art/palette.json, for example {"wall": "#8472c4", "roof": "#3a2c74"}.
Add new colors at the end of that file. Changing the order would recolor every finished model.
It also writes art/palette.png. In Unity every model uses one material with that picture.
"""
import argparse, json, math, os, sys
import bpy, bmesh
import numpy as np

STRONG = ["#e6194b", "#3cb44b", "#ffe119", "#4363d8", "#f58231", "#911eb4", "#46f0f0", "#f032e6"]
CELL, COLS, ROWS = 8, 8, 4  # 32 squares, always. A fixed size keeps old models right when we add a color


def rgb(h):
    h = h.lstrip("#")
    return np.array([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)])


def hexa(c):
    return "#%02x%02x%02x" % tuple(int(round(max(0, min(1, v)) * 255)) for v in c)


def load(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    ext = os.path.splitext(path)[1].lower()
    if ext in (".glb", ".gltf"):
        bpy.ops.import_scene.gltf(filepath=path)
    elif ext == ".fbx":
        bpy.ops.import_scene.fbx(filepath=path)
    elif ext == ".obj":
        bpy.ops.wm.obj_import(filepath=path)
    else:
        sys.exit("Use a .glb, .gltf, .fbx or .obj file.")
    parts = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    if not parts:
        sys.exit("No mesh in this file.")
    bpy.ops.object.select_all(action="DESELECT")
    for o in parts:
        o.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    if len(parts) > 1:
        bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active
    bpy.ops.object.parent_clear(type="CLEAR_KEEP_TRANSFORM")
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if ob.data.has_custom_normals:
        bpy.ops.mesh.customdata_custom_splitnormals_clear()
    # files split the skin at every texture seam: close it again, or removing triangles tears holes
    bm = bmesh.new()
    bm.from_mesh(ob.data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=max(ob.dimensions) * 1e-5)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(ob.data)
    bm.free()
    bpy.ops.object.shade_smooth()
    return ob, len(parts)


def base_colors(ob):
    """One color per face, read from the texture (or the plain material color)."""
    me = ob.data
    me.calc_loop_triangles()
    n = len(me.polygons)
    out = np.full((n, 3), 0.6)
    pix = {}
    for i, m in enumerate(me.materials):
        if not m or not m.node_tree:
            continue
        b = next((x for x in m.node_tree.nodes if x.type == "BSDF_PRINCIPLED"), None)
        if not b:
            continue
        s = b.inputs["Base Color"]
        img = None
        if s.is_linked:
            todo = [s.links[0].from_node]
            while todo and img is None:
                q = todo.pop()
                if q.type == "TEX_IMAGE" and q.image:
                    img = q.image
                else:
                    todo += [l.from_node for x in q.inputs for l in x.links]
        if img:
            w, h = img.size
            a = np.empty(w * h * 4, np.float32)
            img.pixels.foreach_get(a)
            pix[i] = a.reshape(h, w, 4)[:, :, :3]
        else:
            c = np.array(s.default_value[:3])
            pix[i] = np.where(c <= 0.0031308, c * 12.92, 1.055 * np.power(c, 1 / 2.4) - 0.055)
    uv = me.uv_layers.active
    uvs = None
    if uv:
        uvs = np.empty(len(me.loops) * 2, np.float32)
        uv.data.foreach_get("uv", uvs)
        uvs = uvs.reshape(-1, 2)
    for p in me.polygons:
        t = pix.get(p.material_index)
        if t is None:
            continue
        if t.ndim == 1 or uvs is None:
            out[p.index] = t if t.ndim == 1 else 0.6
            continue
        q = uvs[p.loop_start:p.loop_start + p.loop_total]
        c = q.mean(0)
        q = np.vstack([c[None], (q + c) / 2])
        h, w = t.shape[:2]
        out[p.index] = t[np.clip((q[:, 1] % 1 * h).astype(int), 0, h - 1), np.clip((q[:, 0] % 1 * w).astype(int), 0, w - 1)].mean(0)
    return out


def vote(ob, g, k, rounds):
    """Neighbours vote, so that single wrong faces disappear."""
    area = np.array([p.area for p in ob.data.polygons])
    bm = bmesh.new()
    bm.from_mesh(ob.data)
    bm.faces.ensure_lookup_table()
    near = [[f.index for e in p.edges for f in e.link_faces if f.index != p.index] for p in bm.faces]
    bm.free()
    for _ in range(rounds):
        new = g.copy()
        for i, ns in enumerate(near):
            if ns:
                v = np.bincount(g[ns], weights=area[ns], minlength=k)
                v[g[i]] += area[i] * 0.8
                new[i] = v.argmax()
        g = new
    return g


def groups(ob, k):
    """Sort the faces into k color groups by hue. Brightness counts little, because AI textures have shadows painted in."""
    me = ob.data
    col = base_colors(ob)
    area = np.array([p.area for p in me.polygons])
    lin = np.where(col <= 0.04045, col / 12.92, ((col + 0.055) / 1.055) ** 2.4)
    feat = np.hstack([lin / (lin.sum(1, keepdims=True) + 0.02), 0.16 * np.cbrt(lin.mean(1, keepdims=True))])
    wgt = np.sqrt(area / area.mean())
    best = None
    for seed in range(8):
        rng = np.random.default_rng(seed)
        cen = [feat[rng.choice(len(feat), p=wgt / wgt.sum())]]
        for _ in range(k - 1):
            d = np.min([((feat - c) ** 2).sum(1) for c in cen], 0) * wgt
            cen.append(feat[rng.choice(len(feat), p=d / d.sum())] if d.sum() > 0 else cen[0])
        cen = np.array(cen)
        for _ in range(40):
            dist = ((feat[:, None] - cen[None]) ** 2).sum(2)
            q = dist.argmin(1)
            new = np.array([np.average(feat[q == i], axis=0, weights=wgt[q == i]) if (q == i).any() else cen[i] for i in range(k)])
            if np.allclose(new, cen, atol=1e-5):
                break
            cen = new
        cost = (dist.min(1) * wgt).sum()
        if best is None or cost < best[0]:
            best = (cost, q)
    g = best[1]
    g = vote(ob, g, k, 12)
    order = np.argsort([-area[g == i].sum() for i in range(k)])
    rank = np.empty(k, int)
    rank[order] = range(k)
    return rank[g], col, area


def describe(ob, g, col, area):
    z = np.array([p.center.z for p in ob.data.polygons])
    z = (z - z.min()) / max(1e-6, z.max() - z.min())
    up = np.array([p.normal.z for p in ob.data.polygons])
    for i in range(g.max() + 1):
        m = g == i
        if m.any():
            print(f"  group {i}: {100 * area[m].sum() / area.sum():4.0f}% of the surface, average height {100 * np.average(z[m], weights=area[m]):3.0f}%, looking up {100 * np.average(np.clip(up[m], 0, 1), weights=area[m]):3.0f}%, color now {hexa(np.average(col[m], axis=0, weights=area[m]))}, shown in {STRONG[i % 8]}")


def swatches(colors, name="Palette"):
    """A small picture with one square per color, eight in a row, starting at the bottom left."""
    if len(colors) > COLS * ROWS:
        sys.exit(f"Too many colors: {COLS * ROWS} is the limit.")
    w, h = COLS * CELL, ROWS * CELL
    a = np.ones((h, w, 4), np.float32)
    for i, c in enumerate(colors):
        x, y = (i % COLS) * CELL, (i // COLS) * CELL
        a[y:y + CELL, x:x + CELL, :3] = rgb(c)
    img = bpy.data.images.new(name, w, h)
    img.pixels.foreach_set(a.ravel())
    img.update()
    return img


def save(img, path):
    img.filepath_raw, img.file_format = path, "PNG"
    img.save()


def paint(ob, colors, name="Palette"):
    """Give every face one color square. colors is a list of hex values, face.material_index picks one."""
    img = swatches(colors, name)
    me = ob.data
    pick = np.array([p.material_index for p in me.polygons])
    while me.uv_layers:
        me.uv_layers.remove(me.uv_layers[0])
    uv = me.uv_layers.new(name="UVMap")
    for p in me.polygons:
        i = pick[p.index]
        u, v = ((i % COLS) + 0.5) / COLS, ((i // COLS) + 0.5) / ROWS
        for l in p.loop_indices:
            uv.data[l].uv = (u, v)
    me.materials.clear()
    m = bpy.data.materials.new(name)
    if not m.node_tree:
        m.use_nodes = True
    t = m.node_tree.nodes.new("ShaderNodeTexImage")
    t.image, t.interpolation = img, "Closest"
    b = next(x for x in m.node_tree.nodes if x.type == "BSDF_PRINCIPLED")
    b.inputs["Roughness"].default_value = 1
    m.node_tree.links.new(t.outputs["Color"], b.inputs["Base Color"])
    me.materials.append(m)
    for p in me.polygons:
        p.material_index = 0
    return img


def picture(ob, path, size=640):
    """A quick picture without a graphics card."""
    s = bpy.context.scene
    from mathutils import Vector
    c = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam"))
    s.collection.objects.link(c)
    pts = [ob.matrix_world @ v.co for v in ob.data.vertices]
    lo, hi = Vector([min(p[i] for p in pts) for i in range(3)]), Vector([max(p[i] for p in pts) for i in range(3)])
    mid, r = (lo + hi) / 2, (hi - lo).length / 2
    c.location = mid + Vector((0.55, -0.80, 0.34)).normalized() * r * 3.0
    c.rotation_euler = (mid - c.location).to_track_quat("-Z", "Y").to_euler()
    c.data.clip_start, c.data.clip_end = r * 0.05, r * 20
    c.data.lens = 50
    s.camera = c
    l = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    l.data.energy, l.data.angle = 3.2, 0.2
    l.rotation_euler = (0.75, 0.25, 0.6)
    s.collection.objects.link(l)
    w = bpy.data.worlds.new("W")
    s.world = w
    if not w.node_tree:
        w.use_nodes = True
    bg = next(x for x in w.node_tree.nodes if x.type == "BACKGROUND")
    bg.inputs["Color"].default_value, bg.inputs["Strength"].default_value = (0.8, 0.8, 0.85, 1), 0.75
    s.render.engine = "CYCLES"
    s.cycles.samples, s.cycles.use_denoising = 32, False
    s.view_settings.view_transform = "Standard"
    s.render.image_settings.file_format = "PNG"
    s.render.resolution_x = s.render.resolution_y = size
    s.render.filepath = os.path.abspath(path)
    bpy.ops.render.render(write_still=True)


def main():
    args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
    p = argparse.ArgumentParser()
    p.add_argument("job", choices=["look", "build", "palette"])
    p.add_argument("source", nargs="?")
    p.add_argument("target", nargs="?")
    p.add_argument("--groups", type=int, default=5)
    p.add_argument("--map", default="")
    p.add_argument("--height", type=float, default=0)
    p.add_argument("--tris", type=int, default=0)
    p.add_argument("--turn", type=float, default=0, help="degrees around the vertical axis")
    p.add_argument("--palette", default="art/palette.json")
    p.add_argument("--picture", default="")
    a = p.parse_args(args)
    png = os.path.join(os.path.dirname(os.path.abspath(a.palette)), "palette.png")
    if a.job == "palette":
        pal = json.load(open(a.palette, encoding="utf-8"))
        save(swatches(list(pal.values())), png)
        print(f"Palette picture: {png}, {len(pal)} colors")
        return
    if not a.source or (a.job == "build" and not a.target):
        sys.exit("Say which file to read" + (" and where to save." if a.job == "build" else "."))
    ob, parts = load(a.source)
    tris = sum(len(q.vertices) - 2 for q in ob.data.polygons)
    print(f"{os.path.basename(a.source)}: {parts} part(s), {tris} triangles, size {ob.dimensions.x:.2f} x {ob.dimensions.y:.2f} x {ob.dimensions.z:.2f}")
    g, col, area = groups(ob, a.groups)
    describe(ob, g, col, area)
    if a.job == "look":
        ob.data.materials.clear()
        for q in ob.data.polygons:
            q.material_index = 0
        while len(ob.data.materials) < a.groups:
            ob.data.materials.append(bpy.data.materials.new("g"))
        for q in ob.data.polygons:
            q.material_index = int(g[q.index])
        paint(ob, STRONG[:max(a.groups, 1)])
        z = min(v.co.z for v in ob.data.vertices)
        ob.location.z = -z
        out = a.picture or os.path.splitext(a.source)[0] + ".groups.png"
        bpy.context.view_layer.update()
        picture(ob, out)
        print("Picture:", out)
        return
    pal = json.load(open(a.palette, encoding="utf-8"))
    names = list(pal)
    want = dict(x.split("=") for x in a.map.replace(" ", "").split(",") if x)
    for i in range(a.groups):
        if (g == i).any() and str(i) not in want:
            sys.exit(f"Group {i} has no color. Add it to --map.")
    for v in want.values():
        if v not in pal:
            sys.exit(f'"{v}" is not in {a.palette}. Choose from: {", ".join(names)}')
    ob.data.materials.clear()
    for _ in names:
        ob.data.materials.append(bpy.data.materials.new("g"))
    for q in ob.data.polygons:
        q.material_index = names.index(want[str(int(g[q.index]))])
    if a.tris and tris > a.tris:
        m = ob.modifiers.new("Fewer", "DECIMATE")
        m.ratio, m.use_collapse_triangulate = a.tris / tris, True
        bpy.ops.object.modifier_apply(modifier=m.name)
        g = vote(ob, np.array([q.material_index for q in ob.data.polygons]), len(names), 1)
        for q in ob.data.polygons:
            q.material_index = int(g[q.index])
    img = paint(ob, [pal[n] for n in names])
    co = np.array([v.co for v in ob.data.vertices])
    lo, hi = co.min(0), co.max(0)
    k = a.height / (hi[2] - lo[2]) if a.height else 1
    mid = (lo + hi) / 2
    t = math.radians(a.turn)
    for v in ob.data.vertices:
        x, y, z = (v.co.x - mid[0]) * k, (v.co.y - mid[1]) * k, (v.co.z - lo[2]) * k
        v.co = (x * math.cos(t) - y * math.sin(t), x * math.sin(t) + y * math.cos(t), z)
    ob.location = (0, 0, 0)
    ob.name = ob.data.name = os.path.splitext(os.path.basename(a.target))[0]
    bpy.ops.object.shade_auto_smooth(angle=math.radians(38)) if hasattr(bpy.ops.object, "shade_auto_smooth") else None
    os.makedirs(os.path.dirname(os.path.abspath(a.target)), exist_ok=True)
    save(img, png)
    if a.picture:
        bpy.context.view_layer.update()
        picture(ob, a.picture)
    bpy.ops.object.select_all(action="DESELECT")
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob
    if a.target.lower().endswith(".fbx"):
        bpy.ops.export_scene.fbx(filepath=os.path.abspath(a.target), use_selection=True, object_types={"MESH"}, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True, use_mesh_modifiers=True, mesh_smooth_type="FACE", add_leaf_bones=False, path_mode="STRIP")
    else:
        bpy.ops.export_scene.gltf(filepath=os.path.abspath(a.target), use_selection=True, export_apply=True)
    n = sum(len(q.vertices) - 2 for q in ob.data.polygons)
    print(f"Saved {a.target}: {n} triangles, {os.path.getsize(a.target) / 1024:.0f} KB, height {ob.dimensions.z:.2f} m, pivot at the feet. Palette picture: {png}")


main()
