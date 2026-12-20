# -*- coding: utf-8 -*-
import bpy

scene = bpy.data.scenes["01 • Этерия • Шестой голос"]
bpy.context.window.scene = scene
obj = bpy.data.objects.get("Покрытие глав")
print("ground", None if obj is None else (tuple(round(v, 2) for v in obj.location), len(obj.data.vertices), obj.data.vertices[0].co.z))

# Пересобираем землю глав так, чтобы у Моста судеб осталась река.
old = bpy.data.objects.get("Покрытие глав")
if old:
    mesh_old = old.data
    bpy.data.objects.remove(old, do_unlink=True)
    if mesh_old.users == 0:
        bpy.data.meshes.remove(mesh_old)

UV_SCALE = 0.3497
GROUND_Z = 0.28
xs, ys = 46, 62
x0, x1 = -90.0, 90.0
y0, y1 = 500.0, 742.0
verts = []
index = {}
for iy in range(ys):
    y = y0 + (y1 - y0) * iy / (ys - 1)
    for ix in range(xs):
        x = x0 + (x1 - x0) * ix / (xs - 1)
        index[(ix, iy)] = len(verts)
        verts.append((x, y, GROUND_Z))
faces = []
for iy in range(ys - 1):
    for ix in range(xs - 1):
        x = x0 + (x1 - x0) * (ix + 0.5) / (xs - 1)
        y = y0 + (y1 - y0) * (iy + 0.5) / (ys - 1)
        if 646.0 < y < 694.0 and abs(x) > 5.2:
            continue
        a = index[(ix, iy)]
        faces.append((a, a + 1, a + 1 + xs, a + xs))
mesh = bpy.data.meshes.new("Покрытие глав")
mesh.from_pydata(verts, [], faces)
mesh.update()
mesh.materials.append(bpy.data.materials["Этерия • Долина"])
if "Pigment" not in mesh.color_attributes:
    mesh.color_attributes.new(name="Pigment", type="FLOAT_COLOR", domain="CORNER")
if "Surface" not in mesh.uv_layers:
    mesh.uv_layers.new(name="Surface")
pigment = mesh.color_attributes["Pigment"]
uv = mesh.uv_layers["Surface"]
for poly in mesh.polygons:
    for li in poly.loop_indices:
        co = mesh.vertices[mesh.loops[li].vertex_index].co
        uv.data[li].uv = (co.x * UV_SCALE, co.y * UV_SCALE)
        if abs(co.x) < 3.4 and 500 <= co.y <= 700:
            pigment.data[li].color = (1.0, 1.0, 0.66, 1.0)
        elif abs(co.x) < 6.5 and 500 <= co.y <= 700:
            pigment.data[li].color = (1.0, 0.15, 0.62, 1.0)
        else:
            pigment.data[li].color = (0.0, 0.0, 0.70, 1.0)
obj = bpy.data.objects.new("Покрытие глав", mesh)
bpy.data.collections["11 • Главы II и III"].objects.link(obj)
house = bpy.data.objects.get("Дом дальнего берега")
if house:
    house.location = (0.0, 716.0, GROUND_Z)
print("rebuilt ground faces", len(faces))
bpy.ops.wm.save_mainfile()
print("saved")
