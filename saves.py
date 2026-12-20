# -*- coding: utf-8 -*-
from __future__ import annotations

import json
from datetime import datetime
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SAVE_DIR = ROOT / "saves"
SETTINGS_PATH = SAVE_DIR / "settings.json"
SLOT_COUNT = 3

DEFAULT_SETTINGS = {
    "mouse_sens": 1.0,
    "invert_y": False,
    "fullscreen": False,
}


def ensure_dir():
    SAVE_DIR.mkdir(parents=True, exist_ok=True)


def slot_path(slot):
    return SAVE_DIR / f"slot{slot}.json"


def load_settings():
    ensure_dir()
    data = dict(DEFAULT_SETTINGS)
    if SETTINGS_PATH.exists():
        try:
            loaded = json.loads(SETTINGS_PATH.read_text(encoding="utf-8"))
            data.update({key: loaded[key] for key in DEFAULT_SETTINGS if key in loaded})
        except (OSError, ValueError, TypeError):
            pass
    data["mouse_sens"] = max(0.4, min(2.0, float(data["mouse_sens"])))
    data["invert_y"] = bool(data["invert_y"])
    data["fullscreen"] = bool(data["fullscreen"])
    return data


def save_settings(settings):
    ensure_dir()
    payload = {
        "mouse_sens": max(0.4, min(2.0, float(settings.get("mouse_sens", 1.0)))),
        "invert_y": bool(settings.get("invert_y", False)),
        "fullscreen": bool(settings.get("fullscreen", False)),
    }
    SETTINGS_PATH.write_text(json.dumps(payload, ensure_ascii=False, indent=2), encoding="utf-8")
    return payload


def slot_info(slot):
    path = slot_path(slot)
    if not path.exists():
        return None
    try:
        data = json.loads(path.read_text(encoding="utf-8"))
    except (OSError, ValueError, TypeError):
        return None
    return {
        "slot": slot,
        "quest_title": data.get("quest_title", "Поход"),
        "saved_at": data.get("saved_at", ""),
        "level": data.get("state", {}).get("level", 1),
    }


def write_slot(slot, payload):
    ensure_dir()
    path = slot_path(slot)
    path.write_text(json.dumps(payload, ensure_ascii=False, indent=2), encoding="utf-8")
    return path


def read_slot(slot):
    path = slot_path(slot)
    if not path.exists():
        return None
    try:
        return json.loads(path.read_text(encoding="utf-8"))
    except (OSError, ValueError, TypeError):
        return None


def delete_slot(slot):
    path = slot_path(slot)
    if path.exists():
        path.unlink()
        return True
    return False


def stamp():
    return datetime.now().strftime("%d.%m.%Y  %H:%M")
