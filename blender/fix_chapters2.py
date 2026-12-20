# -*- coding: utf-8 -*-
import math
import bpy
from mathutils import Vector

scene = bpy.data.scenes["01 • Этерия • Шестой голос"]

for name in (
    "Лавка оберегов столешница", "Лавка оберегов крыша", "Лавка оберегов прилавок",
    "Лавочник оберегов", "Миньхаус Рейман", "Оберег на лавке 0",
):
    obj = bpy.data.objects.get(name)
    print(name, None if not obj else tuple(round(v, 2) for v in obj.location))

# Собрать лавку заново на площади: стол, навес и продавец лицом к отряду.
wood = bpy.data.materials["Этерия • Дуб"]
cloth = bpy.data.materials["Этерия • Сукно"]
glow = bpy.data.materials["Этерия • Свет эфира"]
col = bpy.data.collections["11 • Глава II • Миньхаус"]

def relink(obj):
    for owner in list(obj.users_collection):
        owner.objects.unlink(obj)
    col.objects.link(obj)

for obj in list(bpy.data.objects):
    if obj.type != "CAMERA" and obj.name.startswith(("Лавка оберегов", "Оберег на лавке", "Шнур оберега")):
        bpy.data.objects.remove(obj, do_unlink=True)

x, y, z = 8.0, 361.4, 0.0
bpy.ops.mesh.primitive_cube_add(size=1, location=(x, y, z + 0.9))
top = bpy.context.object
top.name = "Лавка оберегов столешница"
top.scale = (2.3, 1.05, 0.1)
top.data.materials.append(wood)
relink(top)
for i, ox in enumerate((-0.95, 0.95)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x + ox, y, z + 0.45))
    leg = bpy.context.object
    leg.name = f"Лавка оберегов ножка {i}"
    leg.scale = (0.12, 0.7, 0.9)
    leg.data.materials.append(wood)
    relink(leg)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x + ox, y - 0.4, z + 1.7))
    post = bpy.context.object
    post.name = f"Лавка оберегов столб {i}"
    post.scale = (0.12, 0.12, 1.6)
    post.data.materials.append(wood)
    relink(post)
bpy.ops.mesh.primitive_cube_add(size=1, location=(x, y - 0.15, z + 2.55))
roof = bpy.context.object
roof.name = "Лавка оберегов крыша"
roof.scale = (2.6, 1.5, 0.1)
roof.data.materials.append(cloth)
relink(roof)
for i, ox in enumerate((-0.6, -0.2, 0.2, 0.6)):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=0.09, location=(x + ox, y + 0.15, z + 1.12))
    charm = bpy.context.object
    charm.name = f"Оберег на лавке {i}"
    charm.data.materials.append(glow)
    relink(charm)

seller = bpy.data.objects.get("Лавочник оберегов")
if seller:
    seller.location = (8.0, 360.3, 0.0)
    seller.rotation_euler.z = 0.0

for name, loc in (
    ("Миньхаус Рейман", (8.0, 364.6, 0.0)),
    ("Миньхаус Хура", (6.5, 364.9, 0.0)),
    ("Миньхаус Адриан", (9.5, 364.8, 0.0)),
):
    obj = bpy.data.objects.get(name)
    if obj:
        obj.location = loc
        obj.rotation_euler.z = math.pi

# Уменьшить броню Грома, чтобы было видно фигуру и лицо.
for name, scale in (
    ("Гром нагрудник", (0.85, 0.28, 0.62)),
    ("Гром наплечник л", (0.32, 0.28, 0.2)),
    ("Гром наплечник п", (0.32, 0.28, 0.2)),
):
    obj = bpy.data.objects.get(name)
    if obj:
        obj.scale = scale

gold = bpy.data.materials.get("Этерия • Золото моста")
if gold and gold.use_nodes:
    bsdf = gold.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (0.92, 0.68, 0.18, 1)
    if "Emission Strength" in bsdf.inputs:
        bsdf.inputs["Emission Strength"].default_value = 0.45

def aim(name, loc, target):
    cam = bpy.data.objects.get(name)
    if cam is None:
        data = bpy.data.cameras.new(name)
        cam = bpy.data.objects.new(name, data)
        bpy.data.collections["13 • Камеры глав"].objects.link(cam)
    cam.location = loc
    direction = Vector(target) - Vector(loc)
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()

aim("Лавка оберегов", (4.2, 366.8, 2.15), (8.0, 361.2, 1.35))
aim("Вороны у леса", (21.5, 507.2, 2.3), (27.0, 514.5, 1.35))
aim("Прогалина Грома", (0.2, 579.4, 2.35), (4.2, 586.0, 1.85))
aim("Мост судеб", (-8.2, 658.0, 3.6), (1.0, 688.0, 1.8))

bpy.ops.wm.save_mainfile()
print("FIXED2")
