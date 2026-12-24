"""Builds our own models and a picture of each one. Nothing here opens the Blender window.

    blender -b --factory-startup -P tools/blender/build.py -- hero            one file of tools/blender/models/
    blender -b --factory-startup -P tools/blender/build.py -- village House_1 only the models whose name starts like this

Models go to game/Assets/_Rei/Art/Models/, pictures to builds/check/models/.
A model from Tripo or from Khaled replaces ours: same file name, same names of the parts, same size.
"""
import importlib.util, math, os, sys
sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import bpy
import kit
from mathutils import Vector

OUT = os.path.join(kit.ROOT, "game", "Assets", "_Rei", "Art", "Models")
PICTURES = os.path.join(kit.ROOT, "builds", "check", "models")


def clear():
    for ob in list(bpy.data.objects):
        bpy.data.objects.remove(ob)
    for mesh in list(bpy.data.meshes):
        bpy.data.meshes.remove(mesh)


def rigged(model):
    """One mesh with a skeleton instead of loose parts: every part hangs on its bone, a soft part bends along a row of bones."""
    obs, spec = model.objects(), model.rig
    for ob in [ob for ob in obs if not ob.data.vertices]:  # the part every model begins with, if nothing was put into it
        obs.remove(ob)
        bpy.data.objects.remove(ob)
    # With bones Unity turns the file itself (ModelImport.cs), and that comes out half a turn away from what kit.V was made for.
    # So a toy is turned around here: in Unity it then stands exactly as its numbers say, looking along +z, its left at -x. Checked in the running game.
    for ob in obs:
        ob.location.x, ob.location.y = -ob.location.x, -ob.location.y
        for v in ob.data.vertices:
            v.co.x, v.co.y = -v.co.x, -v.co.y
        ob.data.update()
    V = lambda p: Vector((p[0], p[2], p[1]))
    place = {name: (V(head), V(tail)) for name, parent, head, tail in spec["bones"]}
    for ob in obs:
        how = spec["bind"][ob.name]
        chain = [how] if isinstance(how, str) else list(how)
        groups = {b: ob.vertex_groups.new(name=b) for b in chain}
        joints = [place[b][0] for b in chain] + [place[chain[-1]][1]]
        for v in ob.data.vertices:
            if len(chain) == 1:
                groups[chain[0]].add([v.index], 1.0, "REPLACE")
                continue
            p, best, g = ob.location + v.co, 1e9, 0.0
            for i in range(len(chain)):
                a, way = joints[i], joints[i + 1] - joints[i]
                u = max(0.0, min(1.0, (p - a).dot(way) / max(way.length_squared, 1e-9)))
                d = (p - (a + way * u)).length
                if d < best:
                    best, g = d, i + u
            ws = [max(0.0, min(1.0, (0.5 + spec["blend"] - abs(g - (i + 0.5))) / (2 * spec["blend"]))) for i in range(len(chain))]
            total = sum(ws) or 1.0
            for b, w in zip(chain, ws):
                if w > 0:
                    groups[b].add([v.index], w / total, "REPLACE")
    bpy.ops.object.select_all(action="DESELECT")
    for ob in obs:
        ob.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.object.join()
    mesh = obs[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    mesh.name = mesh.data.name = model.name
    arm = bpy.data.armatures.new(model.name + "_Rig")
    rig = bpy.data.objects.new("Rig", arm)
    bpy.context.scene.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode="EDIT")
    for name, parent, head, tail in spec["bones"]:
        b = arm.edit_bones.new(name)
        b.head, b.tail = place[name]
        if parent:
            b.parent = arm.edit_bones[parent]
    bpy.ops.object.mode_set(mode="OBJECT")
    mesh.parent = rig
    mesh.modifiers.new("Armature", "ARMATURE").object = rig
    return rig, mesh


def export(model):
    if model.rig:
        rig, mesh = rigged(model)
        os.makedirs(OUT, exist_ok=True)
        bpy.ops.object.select_all(action="DESELECT")
        rig.select_set(True)
        mesh.select_set(True)
        bpy.context.view_layer.objects.active = rig
        # Unity turns it the right way round itself (ModelImport.cs): baking the turn here would break the bones.
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, model.name + ".fbx"), use_selection=True, object_types={"ARMATURE", "MESH"}, apply_unit_scale=True,
                                 apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False, mesh_smooth_type="OFF",
                                 use_mesh_modifiers=False, bake_anim=False, colors_type="SRGB", add_leaf_bones=True, use_armature_deform_only=True, path_mode="STRIP")  # the leaf bones tell ToyRig.cs how long the last bone of an ear is
        return [mesh]
    obs = model.objects()
    os.makedirs(OUT, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for ob in obs:
        ob.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, model.name + ".fbx"), use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
                             apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="OFF",
                             use_mesh_modifiers=False, bake_anim=False, colors_type="SRGB", add_leaf_bones=False, path_mode="STRIP")
    return obs


def scene():
    s = bpy.context.scene
    s.render.engine = "BLENDER_EEVEE"
    s.render.resolution_x, s.render.resolution_y = 900, 675
    s.view_settings.view_transform = "Standard"
    s.eevee.taa_render_samples = 16
    w = bpy.data.worlds.new("Night")
    s.world = w
    w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.42, 0.38, 0.72, 1)
    w.node_tree.nodes["Background"].inputs[1].default_value = 0.75
    m = bpy.data.materials.new("Paint")
    m.use_nodes = True
    t = m.node_tree
    c = t.nodes.new("ShaderNodeVertexColor")
    c.layer_name = "Col"
    b = t.nodes["Principled BSDF"]
    b.inputs["Roughness"].default_value = 1.0
    b.inputs["Specular IOR Level"].default_value = 0.0
    t.links.new(c.outputs["Color"], b.inputs["Base Color"])
    t.links.new(c.outputs["Color"], b.inputs["Emission Color"])
    t.links.new(c.outputs["Alpha"], b.inputs["Emission Strength"])
    return m


def sun_and_eye(obs, view, zoom):
    pts = [ob.matrix_world @ Vector(c) for ob in obs for c in ob.bound_box]
    lo = Vector([min(p[i] for p in pts) for i in range(3)])
    hi = Vector([max(p[i] for p in pts) for i in range(3)])
    mid, size = (lo + hi) / 2, (hi - lo).length
    sun = bpy.data.objects.new("Moon", bpy.data.lights.new("Moon", "SUN"))
    sun.data.energy, sun.data.color, sun.data.angle = 3.4, (0.95, 0.92, 1.0), 0.1
    sun.data.use_shadow = False
    yaw, pitch = math.radians(view[0]), math.radians(view[1])
    # the moon stands left above the eye
    sun.rotation_euler = Vector((-math.sin(yaw + 0.9), -math.cos(yaw + 0.9), -0.95)).to_track_quat("-Z", "Y").to_euler()
    cam = bpy.data.objects.new("Eye", bpy.data.cameras.new("Eye"))
    cam.data.lens = 60
    # yaw 0 looks at the side that faces -z in Unity: what the player sees of a thing in front of him
    way = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), math.sin(pitch)))
    cam.location = mid + way * size * 2.15 / zoom
    cam.rotation_euler = (mid - cam.location).to_track_quat("-Z", "Y").to_euler()
    cam.data.clip_end = 2000
    for ob in (sun, cam):
        bpy.context.scene.collection.objects.link(ob)
    bpy.context.scene.camera = cam
    return [sun, cam]


def picture(model, obs, paint, views, zoom=1.0):
    os.makedirs(PICTURES, exist_ok=True)
    for ob in obs:
        ob.data.materials.clear()
        ob.data.materials.append(paint)
    files = []
    for i, view in enumerate(views):
        extra = sun_and_eye(obs, view, zoom)
        f = os.path.join(PICTURES, f"{model.name}-{i}.png")
        bpy.context.scene.render.filepath = f
        bpy.ops.render.render(write_still=True)
        files.append(f)
        for ob in extra:
            bpy.data.objects.remove(ob)
    return files


def sheet(files, cols, name):
    """All pictures of one run in one file, so one look is enough."""
    import numpy as np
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
    out = np.zeros((rows * h, cols * w, 4), dtype=np.float32)
    out[..., 3] = 1
    for i, p in enumerate(pics):
        r, c = divmod(i, cols)
        out[(rows - 1 - r) * h:(rows - r) * h, c * w:(c + 1) * w] = p
    im = bpy.data.images.new("sheet", cols * w, rows * h)
    im.pixels.foreach_set(out.ravel())
    im.filepath_raw, im.file_format = os.path.join(PICTURES, name + ".png"), "PNG"
    im.save()
    print("PICTURE", im.filepath_raw)


def main():
    args = sys.argv[sys.argv.index("--") + 1:]
    spec = importlib.util.spec_from_file_location(args[0], os.path.join(HERE, "models", args[0] + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    clear()
    paint, files, count = scene(), [], 0
    for make in module.MODELS:
        name = make.__name__
        if len(args) > 1 and not any(name.startswith(a) for a in args[1:]):
            continue
        made = make()
        made = made if isinstance(made, tuple) else (made,)  # a house and its glass are two files
        model = made[0]
        views = getattr(module, "VIEWS", {}).get(name, [(25, 14), (205, 14)])
        obs = [ob for one in made for ob in export(one)]
        size = [max((ob.matrix_world @ Vector(c))[i] for ob in obs for c in ob.bound_box) - min((ob.matrix_world @ Vector(c))[i] for ob in obs for c in ob.bound_box) for i in (0, 2, 1)]
        print(f"MODEL {model.name}: {model.triangles()} triangles, {len(obs)} parts, {size[0]:.2f} x {size[1]:.2f} x {size[2]:.2f} m")
        files += picture(model, obs, paint, views)
        count = max(count, len(views))
        clear()
    if files:
        sheet(files, min(4, max(2, len(files))) if len(files) > 4 else len(files), args[0] if len(args) == 1 else args[0] + "-" + args[1])


main()
