# -*- coding: utf-8 -*-
"""Убирает пустые сцены из GLB, иначе загрузчик Panda3D падает."""
from __future__ import annotations

import json
import struct
import sys
from pathlib import Path


def strip(path: Path):
    data = path.read_bytes()
    magic, version, length = struct.unpack_from("<4sII", data, 0)
    if magic != b"glTF":
        raise RuntimeError(path)
    offset = 12
    json_len, json_type = struct.unpack_from("<I4s", data, offset)
    json_start = offset + 8
    payload = json.loads(data[json_start:json_start + json_len])
    scenes = payload.get("scenes") or []
    kept = [scene for scene in scenes if scene.get("nodes")]
    if not kept:
        raise RuntimeError("no scene with nodes")
    payload["scenes"] = kept
    payload["scene"] = 0
    encoded = json.dumps(payload, separators=(",", ":")).encode("utf-8")
    pad = (4 - (len(encoded) % 4)) % 4
    encoded += b" " * pad
    rest = data[json_start + json_len:]
    out = bytearray()
    total = 12 + 8 + len(encoded) + len(rest)
    out += struct.pack("<4sII", b"glTF", version, total)
    out += struct.pack("<I4s", len(encoded), b"JSON")
    out += encoded
    out += rest
    path.write_bytes(out)
    print("stripped", path.name, "scenes", len(kept), "bytes", len(out))


if __name__ == "__main__":
    for item in sys.argv[1:]:
        strip(Path(item))
