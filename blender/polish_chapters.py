# -*- coding: utf-8 -*-
"""Доводит главы II–III до стиля Этерии и ставит лавку на открытую площадь."""
from __future__ import annotations

import math

import bpy
from mathutils import Vector

SCENE = "01 • Этерия • Шестой голос"
COL = "11 • Главы II и III"
STALL_FROM = Vector((9.2, 352.4, 0.0))
STALL_TO = Vector((3.8, 346.6, 0.0))


def scene():
    return bpy.data.scenes[SCENE]


def collection():
    return bpy.data.collections[COL]


def mat(name):
    return bpy.data.materials[name]


def link(obj):
    col = collection()
    for owner in list(obj.users_collection):
        owner.objects.unlink(obj)
    col.objects.link(obj)
    return obj


def set_mat(obj, name):
    if obj is None or obj.type != "MESH":
        return
    obj.data.materials.clear()
    obj.data.materials.append(mat(name))


def box(name, loc, scale, material, rot_z=0.0):
    existing = bpy.data.objects.get(name)
    if existing:
        bpy.data.objects.remove(existing, do_unlink=True)
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    obj.rotation_euler.z = rot_z
    obj.data.materials.append(mat(material))
    return link(obj)


def move_stall():
    delta = STALL_TO - STALL_FROM
    for obj in bpy.data.objects:
        if obj.name.startswith(("Лавка навес", "Лавка нога", "Лавка стойка", "Лавка стол", "Оберег ")):
            obj.location.x += delta.x
            obj.location.y += delta.y
            print("stall", obj.name, tuple(round(v, 2) for v in obj.location))


def restyle_bridge():
    set_mat(bpy.data.objects.get("Мост судеб настил"), "Этерия • Кладка")
    set_mat(bpy.data.objects.get("Мост судеб дорожка"), "Этерия • Брусчатка")
    set_mat(bpy.data.objects.get("Перила л.001"), "Этерия • Дуб")
    set_mat(bpy.data.objects.get("Перила п.001"), "Этерия • Дуб")
    for obj in bpy.data.objects:
        if obj.name.startswith("Столбик "):
            set_mat(obj, "Этерия • Кладка")
    ground = bpy.data.objects.get("Поляна глав")
    if ground:
        set_mat(ground, "Этерия • Трава")
    shore = bpy.data.objects.get("Дальний берег")
    if shore:
        set_mat(shore, "Этерия • Трава")
    clearing = bpy.data.objects.get("Прогалина")
    if clearing:
        set_mat(clearing, "Этерия • Скала")


def add_bypass():
    points = [
        (8.0, 384.0, 0.18),
        (16.0, 392.0, 0.42),
        (26.0, 408.0, 0.18),
        (28.0, 428.0, 0.0),
        (26.0, 450.0, 0.0),
        (16.0, 468.0, 0.0),
        (6.0, 484.0, 0.0),
    ]
    for i, (x, y, rot) in enumerate(points):
        box(f"Обход замка {i}", (x, y, 0.04), (5.4, 10.5, 0.07), "Этерия • Брусчатка", rot_z=rot)
    lantern = bpy.data.objects.get("lantern.048") or bpy.data.objects.get("lantern.001")
    if lantern is None:
        return
    for i, (x, y, _rot) in enumerate(points[1:6]):
        name = f"Фонарь обхода {i}"
        old = bpy.data.objects.get(name)
        if old:
            bpy.data.objects.remove(old, do_unlink=True)
        copy = lantern.copy()
        copy.data = lantern.data
        copy.name = name
        copy.location = (x + 3.1, y, 0.0)
        copy.rotation_euler.z = 0.2 * i
        collection().objects.link(copy)


def add_forest_detail():
    stone = bpy.data.objects.get("stone2") or bpy.data.objects.get("stone0") or bpy.data.objects.get("Камень прогалины 0")
    spots = (
        (-14.0, 492.0, 1.3), (15.0, 508.0, 1.1), (-16.0, 530.0, 1.5),
        (18.0, 552.0, 1.2), (-15.0, 572.0, 1.4), (16.0, 598.0, 1.15),
        (-13.0, 628.0, 1.25), (14.0, 642.0, 1.05),
    )
    if stone is None:
        return
    for i, (x, y, scale) in enumerate(spots):
        name = f"Камень леса {i}"
        old = bpy.data.objects.get(name)
        if old:
            bpy.data.objects.remove(old, do_unlink=True)
        copy = stone.copy()
        copy.data = stone.data
        copy.name = name
        copy.location = (x, y, 0.0)
        copy.rotation_euler.z = i * 0.7
        copy.scale = (scale, scale, scale)
        collection().objects.link(copy)


def main():
    bpy.context.window.scene = scene()
    move_stall()
    restyle_bridge()
    add_bypass()
    add_forest_detail()
    bpy.ops.wm.save_mainfile()
    print("POLISHED")


if __name__ == "__main__":
    main()
