# -*- coding: utf-8 -*-
import bpy
from mathutils import Vector

scene = bpy.data.scenes["01 • Этерия • Шестой голос"]
bpy.context.window.scene = scene
print("FILE", bpy.data.filepath)
print("COLLECTIONS")
for col in bpy.data.collections:
    print(" ", col.name, len(col.objects))

def bounds(obj):
    corners = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    xs = [c.x for c in corners]
    ys = [c.y for c in corners]
    zs = [c.z for c in corners]
    return (round(min(xs), 1), round(max(xs), 1), round(min(ys), 1), round(max(ys), 1), round(min(zs), 1), round(max(zs), 1))

print("LANDMARKS")
for name in ("garage", "fortress", "rampart", "Покрытие • тропы и брусчатка", "Речной предел", "fountain-round.004", "Северные ворота.001"):
    obj = bpy.data.objects.get(name)
    if obj:
        print(name, "loc", tuple(round(v, 2) for v in obj.matrix_world.translation), "bounds", bounds(obj), "mats", [s.material.name if s.material else None for s in obj.material_slots][:6])
    else:
        print(name, "MISSING")

print("MATERIALS")
for mat in bpy.data.materials:
    if mat.name.startswith("Этерия") or "трав" in mat.name.lower() or "брус" in mat.name.lower():
        print(" ", mat.name)

print("CHAPTER COL")
col = bpy.data.collections.get("11 • Главы II и III")
if col:
    print(" count", len(col.objects))
    for obj in sorted(col.objects, key=lambda o: o.name)[:80]:
        mats = [s.material.name if s.material else None for s in obj.material_slots] if obj.type == "MESH" else []
        print(" ", obj.name, obj.type, tuple(round(v, 1) for v in obj.location), tuple(round(v, 1) for v in obj.dimensions), mats[:3])
else:
    print(" missing")

print("MINHAUS COL")
col = bpy.data.collections.get("05 • Мост и Миньхаус")
if col:
    for obj in col.objects:
        print(" ", obj.name, tuple(round(v, 1) for v in obj.matrix_world.translation), bounds(obj) if obj.type == "MESH" else "")
