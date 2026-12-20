# -*- coding: utf-8 -*-
from __future__ import annotations

import sys
from pathlib import Path

from panda3d.core import PNMImage
from ursina import Ursina, Vec3, application, camera, window

ROOT = Path(__file__).resolve().parent
if str(ROOT) not in sys.path:
    sys.path.insert(0, str(ROOT))

from game.actors import Player
from game.data import load_all
from game.menu import MainMenu
from game.state import GameState
from game.ui import GameUI
from game.world import World

OUT = ROOT / "blender" / "eteria_previews"
SHOTS = [
    ("now_menu.png", None, None, True),
    ("now_garage.png", (0.0, 0.0, -14.45), 0, False),
    ("now_square.png", (0.0, 0.0, -3.4), 0, False),
    ("now_gate.png", (0.0, 0.0, 28.0), 0, False),
    ("now_forest.png", (0.0, 0.0, 118.0), 0, False),
    ("now_bridge.png", (0.0, 0.0, 292.0), 0, False),
    ("now_minhaus.png", (0.0, 0.0, 332.0), 0, False),
    ("now_castle.png", (0.0, 0.0, 362.0), 0, False),
    ("now_chapters.png", (0.0, 0.0, 502.0), 0, False),
    ("now_fate.png", (0.0, 0.0, 652.0), 0, False),
]


class Probe:
    def __init__(self):
        self.data = load_all()
        self.state = GameState(self.data)
        self.world = World()
        self.player = Player(self.data["heroes"]["player"])
        self.ui = GameUI(self.state)
        self.menu = MainMenu(self)
        self.index = 0
        self.wait = 40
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
        name, pos, yaw, menu = SHOTS[self.index]
        if menu:
            self.menu.set_visible(True)
            camera.position = Vec3(4.5, 3.4, -8.5)
            camera.look_at(Vec3(0, 1.4, -15.4))
        else:
            self.menu.set_visible(False)
            self.ui.set_hud(False)
            gy = self.world.ground_y(pos[0], pos[2])
            self.player.root.position = Vec3(pos[0], gy, pos[2])
            self.player.root.rotation_y = yaw
            if name == "now_garage.png":
                camera.position = Vec3(1.6, 1.9, -13.2)
                camera.look_at(Vec3(0.0, 1.2, -16.6))
            else:
                camera.position = Vec3(pos[0], gy + 3.4, pos[2] - 7.4)
                camera.look_at(Vec3(pos[0], gy + 1.3, pos[2] + 4.0))
            camera.rotation_z = 0

    def capture(self, name):
        image = PNMImage()
        ok = application.base.win.getScreenshot(image)
        path = OUT / name
        if not ok or image.getXSize() < 16:
            print("shot failed", name, ok, image.getXSize(), flush=True)
            return
        image.write(f"blender/eteria_previews/{name}")
        print("saved", name, path.exists(), image.getXSize(), flush=True)

    def step(self):
        if self.wait > 0:
            self.wait -= 1
            return
        name = SHOTS[self.index][0]
        self.capture(name)
        self.index += 1
        if self.index >= len(SHOTS):
            application.quit()
            self.index = len(SHOTS) - 1
            return
        self.wait = 18
        self.apply_shot()


app = Ursina(title="eteria-probe", development_mode=False, vsync=False)
probe = Probe()


def update():
    probe.step()


app.run()
