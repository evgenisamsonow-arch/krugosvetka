# -*- coding: utf-8 -*-
import bpy

scene = bpy.data.scenes["01 • Этерия • Шестой голос"]
print("collections:")
for col in bpy.data.collections:
    if col.name.startswith("10") or col.name.startswith("11") or "Коллиз" in col.name or "Глав" in col.name:
        print(repr(col.name), "objects", len(col.objects), "children", len(col.children))
        for obj in list(col.objects)[:8]:
            print(" ", obj.name, obj.type, tuple(round(v, 2) for v in obj.location), tuple(round(v, 2) for v in obj.dimensions))

print("chapter collection", bpy.data.collections.get("11 • Главы II и III"))
col = bpy.data.collections.get("11 • Главы II и III")
if col:
    print("chapter objects", len(col.objects))
    for obj in list(col.objects)[:12]:
        print(" ", obj.name, tuple(round(v, 2) for v in obj.location))

print("terrain")
for name in ("Покрытие • тропы и брусчатка", "Речной предел", "garage"):
    obj = bpy.data.objects.get(name)
    print(name, None if obj is None else (tuple(round(v, 2) for v in obj.location), tuple(round(v, 2) for v in obj.dimensions), len(obj.data.vertices) if obj.type == "MESH" else 0))
