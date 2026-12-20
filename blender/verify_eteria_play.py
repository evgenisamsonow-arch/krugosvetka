# -*- coding: utf-8 -*-
from __future__ import annotations

import sys
from pathlib import Path

from panda3d.core import PNMImage
from ursina import Ursina, Vec3, application, camera, window

ROOT = Path(__file__).resolve().parent.parent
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
    ("verify_menu.png", None, None, True),
    ("verify_garage.png", (0.15, 2.05, -13.35), (0.15, 1.1, -16.5), False),
    ("verify_garage_in.png", (0.0, 2.4, -10.2), (0.0, 1.4, 4.0), False),
    ("verify_square.png", (0.0, 4.2, -2.0), (0.0, 1.4, 8.0), False),
    ("verify_seller.png", (3.8, 2.3, 341.6), (3.8, 1.3, 346.6), False),
    ("verify_castle3.png", (8.0, 12.0, 352.0), (0.0, 18.0, 418.0), False),
    ("verify_bypass.png", (28.0, 4.2, 420.0), (28.0, 1.4, 448.0), False),
    ("verify_chapters.png", (0.0, 3.4, 492.0), (0.0, 1.4, 520.0), False),
    ("verify_fate.png", (0.0, 2.8, 652.0), (0.0, 1.6, 680.0), False),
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
        self.wait = 8
        self.menu.set_visible(True)

    def start_new_game(self):
        pass

    def show_saves(self, *args):
        pass

    def show_settings(self, *args):
        pass

    def quit_game(self):
        application.quit()

    def capture(self, name):
        image = PNMImage()
        application.base.win.getScreenshot(image)
        path = OUT / name
        image.write(str(path))
        print("saved", path, image.getXSize(), image.getYSize())

    def step(self):
        if self.wait > 0:
            self.wait -= 1
            return
        if self.index >= len(SHOTS):
            application.quit()
            return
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
        self.capture(name)
        self.index += 1
        self.wait = 3


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    app = Ursina(title="verify-eteria", borderless=False, development_mode=False)
    window.exit_button.visible = False
    probe = Probe()

    def update():
        probe.step()

    app.update = update
    app.run()


if __name__ == "__main__":
    main()
