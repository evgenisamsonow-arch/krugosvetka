import math
from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parent
scene = bpy.context.scene

for obj in bpy.data.objects:
    if obj.type != "FONT":
        continue
    obj.rotation_euler = (math.radians(90), 0.0, math.radians(180))
    obj.data.extrude = 0.015
    for mat in obj.data.materials:
        if mat:
            mat.use_backface_culling = False

views = {
    "Камера гаража": ((0.0, -4.4, 3.1), (72, 0, 180), 28),
    "Камера площади": ((0.0, -20.0, 14.0), (56, 0, 0), 28),
    "Камера моста": ((0.0, 132.0, 6.4), (68, 0, 0), 32),
}
for name, (loc, rot, lens) in views.items():
    cam = bpy.data.objects[name]
    cam.location = loc
    cam.rotation_euler = tuple(math.radians(v) for v in rot)
    cam.data.lens = lens

overview = bpy.data.objects["Камера сверху"]
overview.location = (0.0, 80.0, 120.0)
overview.rotation_euler = (0.0, 0.0, 0.0)
overview.data.type = "ORTHO"
overview.data.ortho_scale = 420

facade_data = bpy.data.cameras.get("Камера фасада") or bpy.data.cameras.new("Камера фасада")
facade = bpy.data.objects.get("Камера фасада")
if facade is None:
    facade = bpy.data.objects.new("Камера фасада", facade_data)
    bpy.data.collections["Камеры"].objects.link(facade)
facade.location = (0.0, -6.4, 2.3)
facade.rotation_euler = (math.radians(80), 0.0, math.radians(180))
facade.data.lens = 32

shots = (
    ("Камера фасада", "preview_arch.png"),
    ("Камера гаража", "preview_garage.png"),
    ("Камера площади", "preview_town.png"),
    ("Камера моста", "preview_bridge.png"),
    ("Камера сверху", "preview_map.png"),
)
for name, filename in shots:
    scene.camera = bpy.data.objects[name]
    scene.render.filepath = str(ROOT / filename)
    bpy.ops.render.render(write_still=True)
scene.camera = bpy.data.objects["Камера гаража"]
bpy.ops.file.pack_all()
bpy.ops.wm.save_mainfile()
print("updated")
