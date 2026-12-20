# -*- coding: utf-8 -*-
from pathlib import Path

import bpy
from mathutils import Vector

OUT = Path(r"C:\Users\Evgeni_Lukas\Krugosvetka\blender\eteria_previews")
scene = bpy.data.scenes["01 • Этерия • Шестой голос"]
bpy.context.window.scene = scene
scene.render.engine = "BLENDER_EEVEE_NEXT"
scene.render.resolution_x = 960
scene.render.resolution_y = 540
scene.render.image_settings.file_format = "PNG"
scene.eevee.taa_render_samples = 8
scene.frame_set(1)
for marker in list(scene.timeline_markers):
    scene.timeline_markers.remove(marker)

cam_data = bpy.data.cameras.new("probe_cam")
cam = bpy.data.objects.new("probe_cam", cam_data)
scene.collection.objects.link(cam)
scene.camera = cam
cam_data.lens = 28

shots = [
    ("blend_garage.png", (4.5, -8.5, 3.4), (0.0, -15.4, 1.4)),
    ("blend_square.png", (0.0, -3.4, 3.4), (0.0, 8.0, 1.3)),
    ("blend_forest.png", (0.0, 88.0, 3.6), (0.0, 104.0, 1.4)),
    ("blend_bridge.png", (0.0, 292.0, 4.2), (0.0, 312.0, 1.6)),
    ("blend_minhaus.png", (0.0, 332.0, 3.6), (0.0, 352.0, 1.4)),
    ("blend_castle.png", (0.0, 362.0, 6.5), (0.0, 410.0, 16.0)),
    ("blend_chapters.png", (0.0, 502.0, 4.2), (0.0, 528.0, 1.4)),
    ("blend_fate.png", (0.0, 652.0, 3.8), (0.0, 676.0, 1.4)),
]

for name, loc, look in shots:
    scene.camera = cam
    cam.location = loc
    direction = Vector(look) - Vector(loc)
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(OUT / name)
    bpy.ops.render.render(write_still=True)
    print("rendered", name, tuple(round(v, 2) for v in cam.location))
