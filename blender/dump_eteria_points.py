# -*- coding: utf-8 -*-
import json
from pathlib import Path

import bpy

OUT = Path(__file__).resolve().parent / "eteria_points.json"
SCENE = "01 • Этерия • Шестой голос"


def main():
    scene = bpy.data.scenes[SCENE]
    rows = []
    for obj in scene.objects:
        if obj.type not in {"MESH", "EMPTY", "FONT"}:
            continue
        cols = [c.name for c in obj.users_collection]
        if "04 • Травы и цветы" in cols or "03 • Лес и скалы" in cols or "10 • Коллизии • включите для прове" in cols:
            continue
        if obj.type == "MESH" and obj.parent and obj.parent.type in {"EMPTY", "ARMATURE"}:
            continue
        loc = obj.matrix_world.translation
        rows.append({
            "name": obj.name,
            "type": obj.type,
            "loc": [round(loc.x, 2), round(loc.y, 2), round(loc.z, 2)],
            "dim": [round(v, 2) for v in obj.dimensions],
            "collections": cols,
        })
    rows.sort(key=lambda item: (item["loc"][1], item["loc"][0], item["name"]))
    OUT.write_text(json.dumps(rows, ensure_ascii=False, indent=2), encoding="utf-8")
    print("points", len(rows))
    for row in rows:
        if row["type"] != "MESH" or max(row["dim"]) > 4:
            print(row["name"], row["loc"], row["dim"], row["collections"])


if __name__ == "__main__":
    main()
