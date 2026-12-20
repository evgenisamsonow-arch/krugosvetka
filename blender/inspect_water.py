# -*- coding: utf-8 -*-
import bpy

obj = bpy.data.objects.get("Речной предел")
mesh = obj.data
zs = [(obj.matrix_world @ v.co).z for v in mesh.vertices]
ys = [(obj.matrix_world @ v.co).y for v in mesh.vertices]
xs = [(obj.matrix_world @ v.co).x for v in mesh.vertices]
print("water verts", len(mesh.vertices), "z", round(min(zs), 3), round(max(zs), 3), "y", round(min(ys), 1), round(max(ys), 1), "x", round(min(xs), 1), round(max(xs), 1))
ground = bpy.data.objects["Поляна глав"]
print("ground", tuple(round(v, 3) for v in ground.location), tuple(round(v, 3) for v in ground.dimensions), ground.data.materials[0].name)
