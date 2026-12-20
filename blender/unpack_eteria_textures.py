# -*- coding: utf-8 -*-
from pathlib import Path

import bpy

OUT = Path(__file__).resolve().parent.parent / "assets" / "eteria"
OUT.mkdir(parents=True, exist_ok=True)

for img in bpy.data.images:
    if img.name.endswith(".png") and img.name[:2].isdigit():
        path = OUT / img.name
        img.filepath_raw = str(path)
        img.file_format = "PNG"
        img.save()
        print("saved", path, list(img.size))
print("done")
