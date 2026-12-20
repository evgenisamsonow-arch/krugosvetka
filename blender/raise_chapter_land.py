# -*- coding: utf-8 -*-
import bpy

SKIP = ("Вода моста судеб", "Мост судеб", "Перила", "Столбик")
RAISE = 0.28

for obj in bpy.data.collections["11 • Главы II и III"].objects:
    if obj.name.startswith(SKIP) or obj.name.startswith("Лавка") or obj.name.startswith("Оберег"):
        continue
    if obj.location.y < 470:
        continue
    obj.location.z += RAISE
    print(obj.name, round(obj.location.z, 3))

bpy.ops.wm.save_mainfile()
print("RAISED")
