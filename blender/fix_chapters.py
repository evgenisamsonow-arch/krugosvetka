# -*- coding: utf-8 -*-
import math
import bpy
from mathutils import Vector

scene = bpy.data.scenes["01 • Этерия • Шестой голос"]
bpy.context.window.scene = scene


def move_tree(root, loc, rot_z=None):
    root.location = loc
    if rot_z is not None:
        root.rotation_euler.z = rot_z


# Земля должна читаться как лес, а не как вода.
ground = bpy.data.objects["Земля могучего леса"]
ground.location.z = 0.05
ground.data.materials.clear()
ground.data.materials.append(bpy.data.materials["Этерия • Трава"])
shore = bpy.data.objects.get("Дальний берег")
if shore:
    shore.location.z = 0.1

# Лавка на открытой площади Миньхауса.
stall_shift = Vector((0.6, 12.5, -1.8))
for obj in bpy.data.objects:
    if obj.name.startswith("Лавка оберегов") or obj.name.startswith("Оберег на лавке") or obj.name.startswith("Шнур оберега"):
        obj.location += stall_shift
seller = bpy.data.objects.get("Лавочник оберегов")
if seller:
    seller.location = (8.0, 360.6, 0.0)
    seller.rotation_euler.z = math.pi

for name, loc in (
    ("Миньхаус Рейман", (6.4, 364.4, 0.0)),
    ("Миньхаус Хура", (4.8, 364.8, 0.0)),
    ("Миньхаус Адриан", (8.0, 364.9, 0.0)),
):
    obj = bpy.data.objects.get(name)
    if obj:
        obj.location = loc
        obj.rotation_euler.z = math.pi

# Отряд и вороны стоят на земле леса, а не над водой.
for name, loc in (
    ("У леса Рейман", (26.5, 512.0, 0.15)),
    ("У леса Хура", (24.8, 512.4, 0.15)),
    ("У леса Адриан", (28.2, 512.3, 0.15)),
):
    obj = bpy.data.objects.get(name)
    if obj:
        obj.location = loc
        obj.rotation_euler.z = 0.15

for obj in bpy.data.objects:
    if obj.name.startswith("Ворон"):
        obj.location.y += 8.0
        if obj.location.z < 1.0:
            obj.location.z = 0.55

# Гром крупнее и ближе к отряду.
grom = bpy.data.objects.get("Миньхаус Гром")
if grom:
    grom.location = (4.0, 586.2, 0.2)
    grom.scale = (1.7, 1.8, 1.55)
for name in ("Гром нагрудник", "Гром наплечник л", "Гром наплечник п", "Гром меч за спиной", "Гром пустая глазница", "Гром зубы"):
    obj = bpy.data.objects.get(name)
    if obj:
        obj.location.y -= 4.3
        obj.location.z += 0.25
        obj.scale *= 1.15

# Камеры
def aim(name, loc, target):
    cam = bpy.data.objects.get(name)
    if not cam:
        return
    cam.location = loc
    direction = Vector(target) - Vector(loc)
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()

aim("Лавка оберегов", (8.0, 368.5, 2.3), (8.0, 361.2, 1.3))
aim("Вороны у леса", (26.5, 504.5, 2.4), (26.5, 514.0, 1.3))
aim("Прогалина Грома", (4.0, 576.5, 2.6), (4.0, 586.0, 1.9))
aim("Мост судеб", (-7.5, 652.0, 3.2), (0.0, 690.0, 1.6))

bpy.ops.wm.save_mainfile()
print("FIXED")
