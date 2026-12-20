# -*- coding: utf-8 -*-
"""Выгружает уже собранную Этерия_игра.blend в assets/eteria для Ursina."""
from __future__ import annotations

import json
from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parent
PROJECT = ROOT.parent
WORK = ROOT / "Этерия_игра.blend"
OUT_DIR = PROJECT / "assets" / "eteria"
SCENE = "01 • Этерия • Шестой голос"
SKIP_COLLECTIONS = {
    "07 • Отряд и жители",
    "08 • Противники",
    "09 • Режиссура и свет",
    "10 • Коллизии • включите для прове",
}


def scene():
    return bpy.data.scenes[SCENE]


def export_colliders():
    boxes = []
    col = bpy.data.collections.get("10 • Коллизии • включите для прове")
    if col:
        for obj in col.objects:
            loc = obj.location
            hw = max(0.25, abs(obj.scale.x))
            hd = max(0.25, abs(obj.scale.y))
            if hw > 48 or hd > 48:
                continue
            boxes.append([round(loc.x, 3), round(loc.y, 3), round(hw, 3), round(hd, 3)])
    boxes.append([0.0, 632.0, 4.5, 0.55])
    boxes.append([3.8, 346.6, 1.4, 0.75])
    boxes.append([-3.4, 668.0, 0.28, 20.0])
    boxes.append([3.4, 668.0, 0.28, 20.0])
    for obj in bpy.data.collections.get("11 • Главы II и III").objects:
        if obj.type != "MESH":
            continue
        if obj.name.startswith("Лес главы") or obj.name.startswith("Камень"):
            loc = obj.matrix_world.translation
            boxes.append([round(loc.x, 3), round(loc.y, 3), 0.7, 0.7])
    (OUT_DIR / "colliders.json").write_text(json.dumps(boxes), encoding="utf-8")
    print("colliders", len(boxes))


def export_heights():
    step = 2.0
    x0, y0 = -140.0, -80.0
    w, h = 141, 410
    grid = [[-20.0 for _ in range(w)] for _ in range(h)]
    for terrain_name in ("Покрытие • тропы и брусчатка", "Покрытие глав"):
        terrain = bpy.data.objects.get(terrain_name)
        if not terrain or terrain.type != "MESH":
            continue
        mesh = terrain.data
        mw = terrain.matrix_world
        for vert in mesh.vertices:
            co = mw @ vert.co
            ix = int(round((co.x - x0) / step))
            iy = int(round((co.y - y0) / step))
            if 0 <= ix < w and 0 <= iy < h:
                if co.z > grid[iy][ix]:
                    grid[iy][ix] = round(co.z, 3)
    for row in grid:
        for i, value in enumerate(row):
            if value < -19.0:
                row[i] = 0.0
    payload = {"step": step, "x0": x0, "y0": y0, "w": w, "h": h, "z": grid}
    (OUT_DIR / "heights.json").write_text(json.dumps(payload), encoding="utf-8")
    print("heights", w, h)


def load_export_image(filename):
    for image in bpy.data.images:
        if image.name == filename or image.name.startswith(filename):
            return image
    path = OUT_DIR / filename
    return bpy.data.images.load(str(path), check_existing=True)


def simple_texture_material(name, filename):
    existing = bpy.data.materials.get(name)
    if existing:
        return existing
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    nodes = material.node_tree.nodes
    links = material.node_tree.links
    nodes.clear()
    output = nodes.new("ShaderNodeOutputMaterial")
    bsdf = nodes.new("ShaderNodeBsdfPrincipled")
    tex = nodes.new("ShaderNodeTexImage")
    tex.image = load_export_image(filename)
    bsdf.inputs["Roughness"].default_value = 0.76
    links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
    links.new(bsdf.outputs["BSDF"], output.inputs["Surface"])
    return material


def split_valley_for_export():
    grass = simple_texture_material("Этерия • Трава долины", "01.png")
    dirt = simple_texture_material("Этерия • Грунт долины", "02.png")
    cobble = simple_texture_material("Этерия • Брусчатка долины", "03.png")
    split = 0
    for obj in scene().objects:
        if obj.type != "MESH":
            continue
        mats = [slot.material.name if slot.material else "" for slot in obj.material_slots]
        if "Этерия • Долина" not in mats:
            continue
        mesh = obj.data
        pigment = mesh.color_attributes.get("Pigment")
        mesh.materials.clear()
        mesh.materials.append(grass)
        mesh.materials.append(dirt)
        mesh.materials.append(cobble)
        if pigment is None:
            for poly in mesh.polygons:
                poly.material_index = 0
            split += 1
            continue
        for poly in mesh.polygons:
            red = green = 0.0
            for li in poly.loop_indices:
                color = pigment.data[li].color
                red += color[0]
                green += color[1]
            count = max(1, len(poly.loop_indices))
            red /= count
            green /= count
            if green >= 0.45:
                poly.material_index = 2
            elif red >= 0.45:
                poly.material_index = 1
            else:
                poly.material_index = 0
        split += 1
        print("split valley", obj.name, "faces", len(mesh.polygons))
    print("valley meshes", split)


def select_export_objects():
    bpy.ops.object.select_all(action="DESELECT")
    count = 0
    for obj in scene().objects:
        cols = {c.name for c in obj.users_collection}
        if cols & SKIP_COLLECTIONS:
            continue
        if obj.type not in {"MESH", "EMPTY", "CURVE", "FONT"}:
            continue
        if obj.name.startswith("Северные ворота") or obj.name == "Врата Грома":
            continue
        obj.hide_set(False)
        obj.hide_viewport = False
        obj.select_set(True)
        count += 1
    print("selected", count)
    return count


def export_gate():
    gate = scene().objects.get("Северные ворота.001") or bpy.data.objects.get("Северные ворота.001")
    if gate is None:
        print("gate missing")
        return
    bpy.ops.object.select_all(action="DESELECT")
    gate.select_set(True)
    bpy.context.view_layer.objects.active = gate
    bpy.ops.export_scene.gltf(
        filepath=str(OUT_DIR / "gate.glb"),
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_yup=True,
    )
    print("gate exported")
    grom = bpy.data.objects.get("Врата Грома")
    if grom is None:
        print("grom gate missing")
        return
    bpy.ops.object.select_all(action="DESELECT")
    grom.select_set(True)
    bpy.context.view_layer.objects.active = grom
    bpy.ops.export_scene.gltf(
        filepath=str(OUT_DIR / "grom_gate.glb"),
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_yup=True,
    )
    print("grom gate exported")


def main():
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    if Path(bpy.data.filepath) != WORK:
        bpy.ops.wm.open_mainfile(filepath=str(WORK))
    bpy.context.window.scene = scene()
    export_colliders()
    export_heights()
    split_valley_for_export()
    select_export_objects()
    bpy.ops.export_scene.gltf(
        filepath=str(OUT_DIR / "map.glb"),
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_yup=True,
        export_texcoords=True,
        export_normals=True,
        export_materials="EXPORT",
    )
    export_gate()
    print("exported", OUT_DIR / "map.glb")


if __name__ == "__main__":
    main()
