# -*- coding: utf-8 -*-
import bpy

scene = bpy.data.scenes["01 • Этерия • Шестой голос"]
bpy.context.window.scene = scene

print("--- chapter objects ---")
col = bpy.data.collections.get("11 • Главы II и III")
for obj in sorted(col.objects, key=lambda o: o.name):
    mats = []
    if obj.type == "MESH":
        mats = [slot.material.name if slot.material else None for slot in obj.material_slots]
    print(obj.name, obj.type, tuple(round(v, 2) for v in obj.location), tuple(round(v, 2) for v in obj.dimensions), mats)

print("--- objects near garage ---")
for obj in scene.objects:
    loc = obj.matrix_world.translation
    if abs(loc.x) < 16 and -28 < loc.y < -6 and obj.type == "MESH":
        print(obj.name, tuple(round(v, 2) for v in loc), tuple(round(v, 2) for v in obj.dimensions), [c.name for c in obj.users_collection])

print("--- objects near minhaus square ---")
for obj in scene.objects:
    loc = obj.matrix_world.translation
    if abs(loc.x) < 20 and 340 < loc.y < 380 and obj.type == "MESH" and obj.dimensions.x + obj.dimensions.y > 1.5:
        print(obj.name, tuple(round(v, 2) for v in loc), tuple(round(v, 2) for v in obj.dimensions))
