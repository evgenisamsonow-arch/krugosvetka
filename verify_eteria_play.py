# -*- coding: utf-8 -*-
from __future__ import annotations

import sys
from pathlib import Path

from panda3d.core import PNMImage
from ursina import Ursina, Vec3, application, camera, window

ROOT = Path(__file__).resolve().parent
if str(ROOT) not in sys.path:
    sys.path.insert(0, str(ROOT))

from game.actors import Npc, Player
from game.data import load_all
from game.menu import MainMenu
from game.state import GameState
from game.ui import GameUI
from game.world import World

OUT = ROOT / "blender" / "eteria_previews"
SHOTS = [
    ("verify_garage.png", (0.2, 1.85, -12.55), (0.1, 1.05, -16.7), False),
    ("verify_castle3.png", (0.0, 11.0, 350.0), (0.0, 20.0, 415.0), False),
    ("verify_chapters.png", (0.0, 4.2, 500.0), (0.0, 1.2, 528.0), False),
    ("verify_bypass.png", (28.0, 4.4, 418.0), (26.0, 1.2, 448.0), False),
]


class Probe:
    def __init__(self):
        self.data = load_all()
        self.state = GameState(self.data)
        self.world = World()
        self.player = Player(self.data["heroes"]["player"])
        self.npcs = [Npc(info) for info in self.data["npcs"] if info["id"] == "charmseller"]
        self.ui = GameUI(self.state)
        self.menu = MainMenu(self)
        self.index = 0
        self.wait = 30
        self.apply_shot()

    def start_new_game(self):
        pass

    def show_saves(self, *args):
        pass

    def show_settings(self, *args):
        pass

    def quit_game(self):
        application.quit()

    def apply_shot(self):
        name, cam, look, menu = SHOTS[self.index]
        if menu:
            self.menu.set_visible(True)
            camera.position = Vec3(4.5, 4.6, -8.0)
            camera.look_at(Vec3(0, 1.5, -15.2))
        else:
            self.menu.set_visible(False)
            self.player.root.position = Vec3(look[0], 0, look[2] - 4)
            camera.position = Vec3(*cam)
            camera.look_at(Vec3(*look))

    def capture(self, name):
        image = PNMImage()
        ok = application.base.win.getScreenshot(image)
        path = OUT / name
        if not ok or image.getXSize() < 16:
            print("shot failed", name, ok, image.getXSize(), flush=True)
            return
        image.write(f"blender/eteria_previews/{name}")
        print("saved", path.name, path.stat().st_size if path.exists() else 0, image.getXSize(), flush=True)

    def step(self):
        if self.wait > 0:
            self.wait -= 1
            return
        self.capture(SHOTS[self.index][0])
        self.index += 1
        if self.index >= len(SHOTS):
            print("done", flush=True)
            application.quit()
            return
        self.apply_shot()
        self.wait = 8


app = Ursina(title="verify-eteria", borderless=False, development_mode=False)
window.exit_button.visible = False
probe = Probe()


def update():
    probe.step()


app.run()
