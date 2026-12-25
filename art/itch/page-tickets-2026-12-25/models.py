"""Photographs the game's models for the itch.io page: clear background, the teal light of a rainy night.
  blender -b --factory-startup -P media/itch/models.py -- <folder with the .fbx files> <where the pictures go> [only these pictures ...]
A model changed? Run it again. A new hero may have other bone names: then change POSES."""
import math, os, sys
import bpy
from mathutils import Matrix, Vector

models, out, *only = sys.argv[sys.argv.index("--") + 1:]

# picture: (model, camera from this side in degrees, camera from above in degrees, longest side in pixels)
PICTURES = {
    "hero": ("Rabbit", 25, 6, 1100), "back": ("Rabbit", 180, 10, 1100), "glide": ("Rabbit", 10, -8, 1200),
    "run": ("Rabbit", 68, 6, 1000), "jump": ("Rabbit", 62, 2, 1000), "look": ("Rabbit", 160, 8, 1000),
    "giant": ("Giant", 0, -3, 1100), "follower": ("Twin", 356, -2, 1200),
    "bus_cut": ("Bus", 18, 4, 1100),
}
# picture: bones (or loose parts) that turn around their own start (name, axis, degrees)
POSES = {
    "run": [("Hips", "X", -14), ("Leg_L", "X", 55), ("Leg_R", "X", -50), ("Arm_L", "X", -60), ("Arm_R", "X", 60), *[(f"Ear_{side}_1", "Z", d) for side, d in (("L", 30), ("R", -30))]],
    "jump": [("Hips", "X", -50), ("Head", "X", 30), ("Leg_L", "X", -35), ("Leg_R", "X", -20), ("Arm_L", "X", 120), ("Arm_R", "X", 120)],
    "look": [("Head", "Y", 140), ("Leg_L", "X", 25), ("Leg_R", "X", -25)],
    "glide": [(ear + side + n, "X", d) for side in "LR" for ear, n, d in (("Ear_", "_1", 50), ("Ear_", "_2", 25), ("Ear_", "_3", 20), ("Arm_", "", 60))],
    "follower": [("Head", "Z", 14), ("Arm_R", "X", 75), ("Hand_R", "X", 30), ("Ear_L_1", "X", -32)],
}
# How fine the hints of the materials are: 700 gives about 110 threads of cloth for every meter, 0.3 one lump of rock in about three meters
WEAVE, GRAIN = 700.0, 0.3
# picture: parts that are left out. The giant's lids are open: the page paints the lamp into the ring.
HIDDEN = {"giant": ["Lid_Up", "Lid_Down"]}

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.engine = "BLENDER_EEVEE"
scene.eevee.taa_render_samples = 32
scene.render.film_transparent = True
scene.view_settings.view_transform = "Standard"
picture = scene.render.image_settings
picture.file_format, picture.color_mode, picture.quality = "WEBP", "RGBA", 90
scene.world = bpy.data.worlds.new("Night")
scene.world.use_nodes = True
sky = scene.world.node_tree.nodes["Background"]
sky.inputs[0].default_value, sky.inputs[1].default_value = (0.34, 0.50, 0.56, 1), 0.65

# The colors are painted on the corners of the models. Their alpha says how much a part glows.
# In the game one shader also gives every part its material. Here only two are hinted at: the weave of cloth and the grain of rock.
paint = bpy.data.materials.new("Paint")
paint.use_nodes = True
tree = paint.node_tree
color, surface = tree.nodes.new("ShaderNodeVertexColor"), tree.nodes["Principled BSDF"]
surface.inputs["Roughness"].default_value, surface.inputs["Specular IOR Level"].default_value = 1, 0


def node(kind, operation=None, **inputs):
    """A node whose inputs are numbers, or the outputs of other nodes."""
    made = tree.nodes.new("ShaderNode" + kind)
    if operation:
        made.operation = operation
    for key, value in inputs.items():
        socket = made.inputs[int(key[1:])] if key[1:].isdigit() else made.inputs[key]
        if hasattr(value, "links"):
            tree.links.new(value, socket)
        else:
            socket.default_value = value
    return made


place, made_of = tree.nodes.new("ShaderNodeNewGeometry").outputs["Position"], tree.nodes.new("ShaderNodeUVMap")
made_of.uv_map = "Mat"  # its x is the number of the material: MAT in tools/blender/kit.py
number = node("SeparateXYZ", Vector=made_of.outputs["UV"]).outputs["X"]
is_one_of = lambda *numbers: sum_of([node("Math", "COMPARE", i0=number, i1=n, i2=0.5).outputs[0] for n in numbers])
sum_of = lambda parts: parts[0] if len(parts) == 1 else node("Math", "ADD", i0=parts[0], i1=sum_of(parts[1:])).outputs[0]
threads = node("VectorMath", "SINE", i0=node("VectorMath", "SCALE", i0=place, Scale=WEAVE).outputs[0]).outputs[0]
weave = node("Math", "MULTIPLY", i0=node("VectorMath", "DOT_PRODUCT", i0=threads, i1=(0.33, 0.33, 0.33)).outputs["Value"], i1=is_one_of(6, 14)).outputs[0]
lumps = node("Math", "SUBTRACT", i0=node("TexNoise", Vector=place, Scale=GRAIN, Detail=8.0, Roughness=0.65).outputs[0], i1=0.5).outputs[0]
grain = node("Math", "MULTIPLY", i0=lumps, i1=is_one_of(1, 2, 12)).outputs[0]
high = sum_of([node("Math", "MULTIPLY", i0=weave, i1=0.9 / WEAVE).outputs[0], node("Math", "MULTIPLY", i0=grain, i1=0.8 / GRAIN).outputs[0]])
shade = sum_of([node("Math", "MULTIPLY_ADD", i0=weave, i1=0.07, i2=1.0).outputs[0], node("Math", "MULTIPLY", i0=grain, i1=0.9).outputs[0]])
painted = node("VectorMath", "SCALE", i0=color.outputs["Color"], Scale=shade).outputs[0]
tree.links.new(painted, surface.inputs["Base Color"])
tree.links.new(node("Bump", Height=high).outputs[0], surface.inputs["Normal"])
tree.links.new(color.outputs["Color"], surface.inputs["Emission Color"])
tree.links.new(color.outputs["Alpha"], surface.inputs["Emission Strength"])


def sun(angle, height, strength, tint, shadow):
    lamp = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    lamp.data.energy, lamp.data.color, lamp.data.angle, lamp.data.use_shadow = strength, tint, 0.15, shadow
    lamp.rotation_euler = Vector((-math.sin(angle), -math.cos(angle), height)).to_track_quat("-Z", "Y").to_euler()
    scene.collection.objects.link(lamp)
    return lamp


for name, (model, side, above, size) in PICTURES.items():
    if only and name not in only:
        continue
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(models, model + ".fbx"), colors_type="SRGB")
    new = [o for o in bpy.data.objects if o not in old]
    parts = [o for o in new if o.type == "MESH"]
    rigs = [o for o in new if o.type == "ARMATURE"]
    for part in parts:
        part.data.materials.clear()
        part.data.materials.append(paint)
        for face in part.data.polygons:
            face.material_index = 0
        if part.data.color_attributes:
            color.layer_name = part.data.color_attributes[0].name
    for part in [p for p in parts if p.name in HIDDEN.get(name, [])]:
        parts.remove(part)
        part.hide_render = True
    bpy.context.view_layer.update()
    for part_name, axis, degrees in POSES.get(name, []):
        bones = [b for rig in rigs for b in rig.pose.bones if b.name == part_name]
        found = [p for p in parts if p.name.startswith(part_name)]
        if not bones and not found:
            print(f"WARNING {name}: {model} has no bone or part '{part_name}'. It has: {', '.join(sorted([b.name for rig in rigs for b in rig.pose.bones] + [p.name for p in parts]))}")
        for bone in bones:
            bone.rotation_mode = "XYZ"
            setattr(bone.rotation_euler, axis.lower(), getattr(bone.rotation_euler, axis.lower()) + math.radians(degrees))
        for part in found:
            at = part.matrix_world.translation.copy()
            part.matrix_world = Matrix.Translation(at) @ Matrix.Rotation(math.radians(degrees), 4, axis) @ Matrix.Translation(-at) @ part.matrix_world
    bpy.context.view_layer.update()

    # A camera from far away whose picture ends exactly where the model ends. A model with bones is measured in its pose.
    graph = bpy.context.evaluated_depsgraph_get()
    points = []
    for part in parts:
        posed = part.evaluated_get(graph)
        points += [posed.matrix_world @ v.co for v in posed.data.vertices]
    a, b = math.radians(side), math.radians(above)
    way = Vector((math.sin(a) * math.cos(b), math.cos(a) * math.cos(b), math.sin(b)))
    low, high = (Vector([f(p[i] for p in points) for i in range(3)]) for f in (min, max))
    camera = bpy.data.objects.new("Eye", bpy.data.cameras.new("Eye"))
    camera.location = (low + high) / 2 + way * (high - low).length * 3
    turn = (-way).to_track_quat("-Z", "Y")
    camera.rotation_euler, camera.data.clip_end = turn.to_euler(), 9999
    scene.collection.objects.link(camera)
    scene.camera = camera
    seen = [turn.to_matrix().inverted() @ (p - camera.location) for p in points]
    xs, ys = [p.x / -p.z for p in seen], [p.y / -p.z for p in seen]
    wide, tall = (max(xs) - min(xs)) * 1.04, (max(ys) - min(ys)) * 1.04
    big = max(wide, tall)
    scene.render.resolution_x, scene.render.resolution_y = max(8, int(size * wide / big)), max(8, int(size * tall / big))
    camera.data.sensor_width, camera.data.lens = 36, 36 / big
    camera.data.shift_x, camera.data.shift_y = (max(xs) + min(xs)) / 2 / big, (max(ys) + min(ys)) / 2 / big

    lamps = [sun(a + 0.9, -0.95, 3.0, (1, 0.95, 0.86), True), sun(a + 3.6, -0.35, 2.2, (0.30, 0.78, 0.86), False)]
    scene.render.filepath = os.path.join(os.path.abspath(out), name + ".webp")
    bpy.ops.render.render(write_still=True)
    for o in [*new, camera, *lamps]:
        bpy.data.objects.remove(o)
