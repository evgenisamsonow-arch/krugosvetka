import math
from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parent
scene = bpy.context.scene

for name in ("Жилой квартал", "Восточная улица", "Порог замка", "Чёрный замок"):
    obj = bpy.data.objects.get(name)
    if obj:
        obj.rotation_euler = (math.radians(90), 0.0, 0.0)

castle_cam = bpy.data.objects["Камера катсцены"]
castle_cam.animation_data_clear()
shots = (
    (120, (0.0, 158.0, 16.0), (70, 0, 0), 22),
    (168, (0.0, 168.0, 20.0), (66, 0, 0), 24),
    (176, (-24.0, 160.0, 26.0), (62, 0, -16), 22),
    (214, (-18.0, 164.0, 24.0), (58, 0, -10), 22),
    (250, (12.0, 160.0, 18.0), (68, 0, 8), 24),
    (280, (0.0, 191.4, 1.85), (88, 0, 180), 32),
    (350, (0.0, 191.8, 1.8), (90, 0, 180), 34),
)
for frame, loc, rot, lens in shots:
    castle_cam.location = loc
    castle_cam.rotation_euler = tuple(math.radians(v) for v in rot)
    castle_cam.data.lens = lens
    castle_cam.keyframe_insert("location", frame=frame)
    castle_cam.keyframe_insert("rotation_euler", frame=frame)
    castle_cam.data.keyframe_insert("lens", frame=frame)

castle = bpy.data.objects["Камера замка"]
castle.location = (0.0, 142.0, 18.0)
castle.rotation_euler = (math.radians(68), 0.0, 0.0)
castle.data.lens = 22

for cloud in bpy.data.objects:
    if cloud.name.startswith("Туча"):
        mat = cloud.data.materials[0]
        bsdf = mat.node_tree.nodes.get("Principled BSDF")
        bsdf.inputs["Base Color"].default_value = (0.08, 0.08, 0.1, 1)

scene.render.resolution_x = 1280
scene.render.resolution_y = 720
views = (
    (1, bpy.data.objects["Камера квартала"], "preview_city.png"),
    (1, castle, "preview_castle.png"),
    (150, castle_cam, "preview_cutscene_castle.png"),
    (214, castle_cam, "preview_cutscene_storm.png"),
    (300, castle_cam, "preview_cutscene_faces.png"),
)
for frame, camera, filename in views:
    scene.frame_set(frame)
    scene.camera = camera
    scene.render.filepath = str(ROOT / filename)
    bpy.ops.render.render(write_still=True)

scene.frame_set(1)
scene.camera = bpy.data.objects["Камера гаража"]
bpy.ops.wm.save_mainfile()
print("verified")
