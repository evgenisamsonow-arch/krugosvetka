# -*- coding: utf-8 -*-
import bpy

dx, dy = -15.2, -4.4
moved = 0
for obj in bpy.data.objects:
    if obj.name.startswith("Лавка") or obj.name.startswith("Оберег"):
        obj.location.x += dx
        obj.location.y += dy
        moved += 1
        print(obj.name, tuple(round(v, 2) for v in obj.location))
bpy.ops.wm.save_mainfile()
print("moved", moved)
