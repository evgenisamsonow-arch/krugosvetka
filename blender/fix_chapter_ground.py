# -*- coding: utf-8 -*-
import bpy

for name in ("Поляна глав", "Дальний берег", "Прогалина", "Тропа за замком", "Тропа леса", "Тропа прогалины"):
    obj = bpy.data.objects.get(name)
    if not obj or obj.type != "MESH":
        print(name, "missing")
        continue
    mesh = obj.data
    up = 0
    down = 0
    for poly in mesh.polygons:
        normal = obj.matrix_world.to_3x3() @ poly.normal
        if normal.z >= 0:
            up += 1
        else:
            down += 1
    print(name, "faces", len(mesh.polygons), "up", up, "down", down, "z", round(obj.location.z, 3))
    if down > up:
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        bpy.ops.object.mode_set(mode="EDIT")
        bpy.ops.mesh.select_all(action="SELECT")
        bpy.ops.mesh.flip_normals()
        bpy.ops.object.mode_set(mode="OBJECT")
        obj.select_set(False)
        print(" flipped", name)

# Толще и выше воды, чтобы земля читалась с дороги.
ground = bpy.data.objects["Поляна глав"]
ground.location.z = 0.22
ground.scale.z = 2.4
shore = bpy.data.objects.get("Дальний берег")
if shore:
    shore.location.z = 0.22
    shore.scale.z = 2.4

bpy.ops.wm.save_mainfile()
print("GROUND FIXED")
