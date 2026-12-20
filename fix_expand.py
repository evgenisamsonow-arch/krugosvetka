import math
from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parent
scene = bpy.context.scene

for index, obj in enumerate(bpy.data.objects):
    if not obj.name.startswith("Аура "):
        continue
    obj.animation_data_clear()
    obj.scale = (1.0, 1.0, 0.78)
    obj.keyframe_insert("scale", frame=1)
    obj.scale = (1.08, 1.08, 0.86)
    obj.keyframe_insert("scale", frame=48)
    obj.scale = (1.0, 1.0, 0.78)
    obj.keyframe_insert("scale", frame=96)
    if obj.animation_data and obj.animation_data.action:
        for fcurve in obj.animation_data.action.fcurves:
            fcurve.modifiers.new("CYCLES")
    mat = obj.data.materials[0]
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Alpha"].default_value = 0.18
    bsdf.inputs["Emission Strength"].default_value = 0.8
    bsdf.inputs["Base Color"].default_value = (0.04, 0.01, 0.06, 1)

for name in ("Рейман испуг", "Хура испуг", "Адриан испуг"):
    hero = bpy.data.objects[name]
    hero.rotation_euler[2] = math.radians(180)

cam = bpy.data.objects["Камера катсцены"]
cam.animation_data_clear()
shots = (
    (120, (0.0, 196.0, 9.0), (76, 0, 0), 26),
    (168, (0.0, 204.0, 13.0), (72, 0, 0), 32),
    (176, (-14.0, 198.0, 18.0), (66, 0, -16), 28),
    (250, (8.0, 192.0, 12.0), (74, 0, 10), 28),
    (280, (0.0, 189.6, 1.95), (86, 0, 180), 42),
    (350, (0.0, 189.3, 1.88), (88, 0, 180), 48),
)
for frame, loc, rot, lens in shots:
    cam.location = loc
    cam.rotation_euler = tuple(math.radians(v) for v in rot)
    cam.data.lens = lens
    cam.keyframe_insert("location", frame=frame)
    cam.keyframe_insert("rotation_euler", frame=frame)
    cam.data.keyframe_insert("lens", frame=frame)

city = bpy.data.objects["Камера квартала"]
city.location = (-36.0, -10.0, 18.0)
city.rotation_euler = (math.radians(58), 0.0, 0.0)
city.data.lens = 24

castle = bpy.data.objects["Камера замка"]
castle.location = (0.0, 168.0, 10.0)
castle.rotation_euler = (math.radians(72), 0.0, 0.0)
castle.data.lens = 24

face_light = bpy.data.lights.get("Свет лиц") or bpy.data.lights.new("Свет лиц", "AREA")
face_light.energy = 250
face_light.color = (0.72, 0.78, 1.0)
face_light.size = 4
light_obj = bpy.data.objects.get("Свет лиц")
if light_obj is None:
    light_obj = bpy.data.objects.new("Свет лиц", face_light)
    bpy.data.collections["Катсцена"].objects.link(light_obj)
light_obj.location = (0.0, 190.2, 2.4)
light_obj.rotation_euler = (math.radians(70), 0.0, math.radians(180))
light_obj.hide_render = True
light_obj.hide_viewport = True
light_obj.keyframe_insert("hide_render", frame=1)
light_obj.keyframe_insert("hide_viewport", frame=1)
light_obj.hide_render = False
light_obj.hide_viewport = False
light_obj.keyframe_insert("hide_render", frame=280)
light_obj.keyframe_insert("hide_viewport", frame=280)

sun = bpy.data.objects.get("Солнце")
if sun:
    sun.data.animation_data_clear()
    sun.data.energy = 2.4
    sun.data.keyframe_insert("energy", frame=120)
    sun.data.energy = 0.7
    sun.data.keyframe_insert("energy", frame=176)

scene.render.resolution_x = 1280
scene.render.resolution_y = 720
views = (
    (1, city, "preview_city.png"),
    (1, castle, "preview_castle.png"),
    (150, cam, "preview_cutscene_castle.png"),
    (216, cam, "preview_cutscene_storm.png"),
    (300, cam, "preview_cutscene_faces.png"),
)
for frame, camera, filename in views:
    scene.frame_set(frame)
    scene.camera = camera
    scene.render.filepath = str(ROOT / filename)
    bpy.ops.render.render(write_still=True)

scene.frame_set(1)
scene.camera = bpy.data.objects["Камера гаража"]
bpy.ops.wm.save_mainfile()
print("fixed")
