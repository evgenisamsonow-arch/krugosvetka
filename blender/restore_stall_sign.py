# -*- coding: utf-8 -*-
import bpy

sign = bpy.data.objects.get("Лавка Эфира")
if sign:
    sign.location = (-13.2, -4.8, 5.2)
    print("restored", tuple(round(v, 2) for v in sign.location))
else:
    print("sign missing")
bpy.ops.wm.save_mainfile()
