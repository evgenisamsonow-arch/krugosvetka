# -*- coding: utf-8 -*-
"""Чистит старую Кругосветку и достраивает главы объектами Этерии."""
from __future__ import annotations

import math

import bpy
from mathutils import Vector

SCENE = "01 • Этерия • Шестой голос"
CHAPTER = "11 • Главы II и III"
OLD_SCENE = "00 • Исходная Кругосветка"
OLD_COLLECTIONS = (
    "Аура",
    "Буря",
    "Враги",
    "Гараж",
    "Город",
    "Дорога",
    "Жилой город",
    "Жители",
    "Замок",
    "Камеры",
    "Карта",
    "Катсцена",
    "Мост",
    "Персонажи",
)
UV_SCALE = 0.3497
GROUND_Z = 0.28


def scene():
    return bpy.data.scenes[SCENE]


def chapter_col():
    col = bpy.data.collections.get(CHAPTER)
    if col is None:
        col = bpy.data.collections.new(CHAPTER)
        scene().collection.children.link(col)
    return col


def mat(name):
    return bpy.data.materials[name]


def link_chapter(obj):
    col = chapter_col()
    for owner in list(obj.users_collection):
        owner.objects.unlink(obj)
    col.objects.link(obj)
    return obj


def remove_obj(name):
    obj = bpy.data.objects.get(name)
    if obj:
        bpy.data.objects.remove(obj, do_unlink=True)


def remove_prefixed(prefixes):
    for obj in list(bpy.data.objects):
        if obj.name.startswith(prefixes):
            bpy.data.objects.remove(obj, do_unlink=True)


def copy_mesh(source_name, new_name, loc, rot_z=0.0, scale=1.0):
    source = bpy.data.objects.get(source_name)
    if source is None:
        print("missing source", source_name)
        return None
    remove_obj(new_name)
    copy = source.copy()
    copy.data = source.data
    copy.name = new_name
    copy.location = loc
    copy.rotation_euler = (0.0, 0.0, rot_z)
    if isinstance(scale, (int, float)):
        copy.scale = (scale, scale, scale)
    else:
        copy.scale = scale
    chapter_col().objects.link(copy)
    return copy


def clean_old_world():
    old = bpy.data.scenes.get(OLD_SCENE)
    if old:
        bpy.data.scenes.remove(old)
        print("removed old scene")
    for name in OLD_COLLECTIONS:
        col = bpy.data.collections.get(name)
        if col is None:
            continue
        for obj in list(col.objects):
            owners = [c.name for c in obj.users_collection]
            if all(owner in OLD_COLLECTIONS or owner == name for owner in owners):
                bpy.data.objects.remove(obj, do_unlink=True)
        for parent in bpy.data.collections:
            if col.name in parent.children:
                parent.children.unlink(col)
        for sc in bpy.data.scenes:
            if col.name in sc.collection.children:
                sc.collection.children.unlink(col)
        bpy.data.collections.remove(col)
        print("removed collection", name)
    bpy.context.window.scene = scene()


def ensure_color_and_uv(mesh):
    if "Pigment" not in mesh.color_attributes:
        mesh.color_attributes.new(name="Pigment", type="FLOAT_COLOR", domain="CORNER")
    if "Surface" not in mesh.uv_layers:
        mesh.uv_layers.new(name="Surface")
    mesh.uv_layers.active = mesh.uv_layers["Surface"]
    return mesh.color_attributes["Pigment"], mesh.uv_layers["Surface"]


def paint_ground(mesh, pigment_fn):
    pigment, uv = ensure_color_and_uv(mesh)
    for poly in mesh.polygons:
        for li in poly.loop_indices:
            vi = mesh.loops[li].vertex_index
            co = mesh.vertices[vi].co
            uv.data[li].uv = (co.x * UV_SCALE, co.y * UV_SCALE)
            pigment.data[li].color = pigment_fn(co.x, co.y)


def chapter_pigment(x, y):
    # Главная тропа и площадь у моста — брусчатка, обочины — грунт, дальше трава.
    if abs(x) < 3.4 and 500 <= y <= 700:
        return (1.0, 1.0, 0.66, 1.0)
    if abs(x) < 6.5 and 500 <= y <= 700:
        return (1.0, 0.15, 0.62, 1.0)
    if 28 < x < 52 and 380 < y < 490:
        return (1.0, 0.55, 0.62, 1.0)
    if abs(x) < 8 and 340 < y < 380:
        return (1.0, 1.0, 0.66, 1.0)
    return (0.0, 0.0, 0.70, 1.0)


def build_chapter_ground():
    remove_obj("Покрытие глав")
    remove_obj("Поляна глав")
    remove_obj("Земля могучего леса")
    remove_obj("Дальний берег")
    xs = 46
    ys = 62
    x0, x1 = -90.0, 90.0
    y0, y1 = 500.0, 742.0
    verts = []
    faces = []
    for iy in range(ys):
        y = y0 + (y1 - y0) * iy / (ys - 1)
        for ix in range(xs):
            x = x0 + (x1 - x0) * ix / (xs - 1)
            verts.append((x, y, GROUND_Z))
    for iy in range(ys - 1):
        for ix in range(xs - 1):
            a = iy * xs + ix
            faces.append((a, a + 1, a + 1 + xs, a + xs))
    mesh = bpy.data.meshes.new("Покрытие глав")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    mesh.materials.append(mat("Этерия • Долина"))
    paint_ground(mesh, chapter_pigment)
    obj = bpy.data.objects.new("Покрытие глав", mesh)
    chapter_col().objects.link(obj)
    print("chapter ground", len(verts), "verts")


def rebuild_stall():
    remove_prefixed(("Лавка ", "Оберег ", "Шнур "))
    stall = copy_mesh("stall-green.002", "Лавка оберегов", (3.8, 346.6, 0.0), rot_z=math.pi)
    glow = mat("Этерия • Свет эфира")
    for i, ox in enumerate((-0.55, -0.18, 0.18, 0.55)):
        bpy.ops.mesh.primitive_uv_sphere_add(radius=0.09, location=(3.8 + ox, 347.15, 1.18), segments=12, ring_count=8)
        charm = bpy.context.object
        charm.name = f"Оберег {i}"
        charm.data.materials.append(glow)
        link_chapter(charm)
    print("stall", None if stall is None else tuple(round(v, 2) for v in stall.location))


def rebuild_bridge():
    remove_prefixed(("Мост судеб", "Перила ", "Столбик ", "Арка судеб", "Вода моста"))
    bridge = copy_mesh("bridge", "Мост судеб", (0.0, 668.0, 0.15), rot_z=0.0, scale=(1.05, 1.35, 1.0))
    print("fate bridge", None if bridge is None else tuple(round(v, 2) for v in bridge.dimensions))


def rebuild_shore_house():
    remove_obj("Дом берега")
    remove_obj("Крыша берега")
    house = copy_mesh("house0", "Дом дальнего берега", (0.0, 712.0, GROUND_Z), rot_z=math.pi, scale=1.15)
    print("shore house", None if house is None else house.name)


def rebuild_gate():
    remove_obj("Врата Грома")
    gate = copy_mesh("Северные ворота.001", "Врата Грома", (0.0, 632.0, GROUND_Z), rot_z=0.0, scale=(1.35, 1.2, 1.15))
    print("grom gate", None if gate is None else tuple(round(v, 2) for v in gate.location))


def rebuild_bypass():
    remove_prefixed(("Обход замка", "Фонарь обхода"))
    lantern = "lantern.048" if bpy.data.objects.get("lantern.048") else "lantern.001"
    points = ((18.0, 392.0), (28.0, 412.0), (32.0, 436.0), (26.0, 460.0), (14.0, 482.0))
    for i, (x, y) in enumerate(points):
        copy_mesh(lantern, f"Фонарь обхода {i}", (x + 3.2, y, 0.0), rot_z=0.15 * i)


def densify_forest():
    oaks = [name for name in ("oak0", "oak1", "oak2", "oak3") if bpy.data.objects.get(name)]
    pines = [name for name in ("pine0", "pine1", "pine2", "pine3") if bpy.data.objects.get(name)]
    stones = [name for name in ("stone0", "stone1", "stone2", "stone3") if bpy.data.objects.get(name)]
    if not oaks:
        print("no oaks")
        return
    index = 0
    for y in range(512, 700, 11):
        for x in (-62, -48, -36, -24, 24, 36, 48, 62):
            src = oaks[index % len(oaks)] if index % 3 else (pines[index % len(pines)] if pines else oaks[0])
            copy_mesh(src, f"Дерево главы {index}", (x + (index % 3) - 1, y + (index % 5) * 0.35, GROUND_Z), rot_z=index * 0.55, scale=0.92 + (index % 4) * 0.06)
            index += 1
    if stones:
        for i, (x, y, s) in enumerate(((-18, 520, 1.2), (20, 544, 1.0), (-22, 568, 1.35), (19, 590, 1.1), (-17, 624, 1.25), (16, 648, 1.05))):
            copy_mesh(stones[i % len(stones)], f"Валун главы {i}", (x, y, GROUND_Z), rot_z=i * 0.8, scale=s)
    print("forest copies", index)


def restyle_clearing():
    clearing = bpy.data.objects.get("Прогалина")
    if clearing and clearing.type == "MESH":
        clearing.location = (0.0, 612.0, GROUND_Z + 0.02)
        clearing.data.materials.clear()
        clearing.data.materials.append(mat("Этерия • Скала"))


def main():
    bpy.context.window.scene = scene()
    clean_old_world()
    print("CHAPTER BEFORE")
    for obj in sorted(chapter_col().objects, key=lambda o: o.name):
        print(" ", obj.name)
    build_chapter_ground()
    rebuild_stall()
    rebuild_bridge()
    rebuild_shore_house()
    rebuild_gate()
    rebuild_bypass()
    densify_forest()
    restyle_clearing()
    bpy.ops.wm.save_mainfile()
    print("REBUILT", bpy.data.filepath)


if __name__ == "__main__":
    main()
