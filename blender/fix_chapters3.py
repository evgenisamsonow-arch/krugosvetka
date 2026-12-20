# -*- coding: utf-8 -*-
import math
import bpy
from mathutils import Vector

# Лавка на открытом месте площади, без ствола перед камерой.
shift = Vector((-8.0, 0.6, 0.0))
for obj in bpy.data.objects:
    if obj.type != "CAMERA" and obj.name.startswith(("Лавка оберегов", "Оберег на лавке")):
        obj.location += shift

seller = bpy.data.objects.get("Лавочник оберегов")
if seller:
    seller.location = (0.0, 360.9, 0.0)
    seller.rotation_euler.z = 0.0

for name, loc in (
    ("Миньхаус Рейман", (0.0, 365.0, 0.0)),
    ("Миньхаус Хура", (-1.5, 365.3, 0.0)),
    ("Миньхаус Адриан", (1.5, 365.2, 0.0)),
):
    obj = bpy.data.objects.get(name)
    if obj:
        obj.location = loc
        obj.rotation_euler.z = math.pi

# Пол леса темнее и выше воды, отряд стоит на нём.
ground = bpy.data.objects["Земля могучего леса"]
ground.location.z = 0.2
ground.data.materials.clear()
ground.data.materials.append(bpy.data.materials["Этерия • Кора"])
for name in ("У леса Рейман", "У леса Хура", "У леса Адриан"):
    obj = bpy.data.objects.get(name)
    if obj:
        obj.location.z = 0.45
for obj in bpy.data.objects:
    if obj.name.startswith("Ворон") and obj.location.z < 1.2:
        obj.location.z = 0.7

# Лицо Грома: тёмная впадина только на левой половине.
face = bpy.data.objects.get("Гром пустая глазница")
if face:
    face.location = (3.72, 585.85, 2.55)
    face.scale = (0.16, 0.08, 0.34)
teeth = bpy.data.objects.get("Гром зубы")
if teeth:
    teeth.location = (3.74, 585.82, 2.28)
    teeth.scale = (0.16, 0.05, 0.07)

def aim(name, loc, target):
    cam = bpy.data.objects[name]
    cam.location = loc
    direction = Vector(target) - Vector(loc)
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()

aim("Лавка оберегов", (0.0, 368.6, 2.2), (0.0, 361.6, 1.3))
aim("Вороны у леса", (26.5, 506.0, 3.1), (26.5, 515.0, 1.4))
aim("Прогалина Грома", (4.0, 576.8, 2.5), (4.0, 586.0, 1.9))

bpy.ops.wm.save_mainfile()
print("FIXED3")
