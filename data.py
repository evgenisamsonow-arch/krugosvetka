# -*- coding: utf-8 -*-
from __future__ import annotations

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DATA = ROOT / "data"


def load_json(name):
    path = DATA / name
    with path.open(encoding="utf-8") as handle:
        return json.load(handle)


def load_all():
    return {
        "heroes": load_json("heroes.json"),
        "items": load_json("items.json"),
        "quests": load_json("quests.json"),
        "enemies": load_json("enemies.json"),
        "npcs": load_json("npcs.json"),
        "dialogues": load_json("dialogues.json"),
    }
