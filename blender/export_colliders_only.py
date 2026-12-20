# -*- coding: utf-8 -*-
import json
from pathlib import Path

import bpy

OUT = Path(__file__).resolve().parent.parent / "assets" / "eteria" / "colliders.json"
boxes = []
col = bpy.data.collections["10 • Коллизии • включите для прове"]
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
chapter = bpy.data.collections.get("11 • Главы II и III")
if chapter:
    for obj in chapter.objects:
        if obj.type == "MESH" and (obj.name.startswith("Лес главы") or obj.name.startswith("Камень")):
            boxes.append([round(obj.location.x, 3), round(obj.location.y, 3), 0.7, 0.7])
OUT.write_text(json.dumps(boxes), encoding="utf-8")
print("colliders", len(boxes), "sample", boxes[0], boxes[1])
