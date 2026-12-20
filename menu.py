# -*- coding: utf-8 -*-
from __future__ import annotations

from ursina import Button, Panel, Text, camera, color, mouse, rgb

from game.saves import SLOT_COUNT, delete_slot, slot_info


class MainMenu:
    def __init__(self, game):
        self.game = game
        self.screen = "main"
        self.origin = "main"
        self.save_mode = "load"
        self.widgets = []
        self.parked = []
        self.root = Panel(parent=camera.ui, scale=(2, 1.2), color=rgb(10, 12, 16, 150))
        self.card = Panel(parent=camera.ui, scale=(0.72, 0.86), position=(-0.42, 0), color=rgb(16, 18, 24, 230))
        self.title = Text(text="Кругосветка", parent=camera.ui, position=(-0.42, 0.32), origin=(0, 0), scale=1.7)
        self.subtitle = Text(text="Глава I. Подготовка", parent=camera.ui, position=(-0.42, 0.24), origin=(0, 0), scale=1.05, color=rgb(214, 196, 150))
        self.note = Text(text="", parent=camera.ui, position=(-0.42, -0.36), origin=(0, 0), scale=0.9, color=rgb(210, 210, 210))
        self.show_main()

    def park_widgets(self):
        for widget in self.widgets:
            widget.collider = None
            widget.enabled = False
            widget.x = 3
            self.parked.append(widget)
        self.widgets = []

    def add_button(self, text, y, on_click, x=-0.42, scale=(0.42, 0.075), tint=None):
        button = Button(
            text=text,
            parent=camera.ui,
            position=(x, y),
            scale=scale,
            color=tint or rgb(52, 78, 96),
            highlight_color=rgb(74, 108, 128),
            pressed_color=rgb(36, 56, 70),
            text_color=color.white,
            on_click=on_click,
        )
        self.widgets.append(button)
        return button

    def set_visible(self, visible):
        self.root.enabled = visible
        self.card.enabled = visible
        self.title.enabled = visible
        self.subtitle.enabled = visible
        self.note.enabled = visible
        for widget in self.widgets:
            widget.enabled = visible
        if not visible:
            self.park_widgets()
        if visible:
            mouse.locked = False

    def show_main(self):
        self.screen = "main"
        self.origin = "main"
        self.game.state.mode = "menu"
        self.park_widgets()
        self.title.text = "Кругосветка"
        self.subtitle.text = "Глава I. Подготовка"
        self.note.text = "Трое парней из Мили'она собираются пройти мир пешком."
        self.add_button("Начать", 0.10, self.game.start_new_game)
        self.add_button("Сохранения", 0.00, lambda: self.show_saves("load", "main"))
        self.add_button("Настройки", -0.10, lambda: self.show_settings("main"))
        self.add_button("Выход", -0.20, self.game.quit_game, tint=rgb(92, 52, 52))
        self.set_visible(True)

    def show_pause(self):
        self.screen = "pause"
        self.origin = "pause"
        self.game.state.mode = "pause"
        self.park_widgets()
        self.title.text = "Пауза"
        self.subtitle.text = "Кругосветка"
        self.note.text = "Esc — вернуться в игру"
        self.add_button("Продолжить", 0.10, self.game.resume_game)
        self.add_button("Сохранить", 0.00, lambda: self.show_saves("save", "pause"))
        self.add_button("Настройки", -0.10, lambda: self.show_settings("pause"))
        self.add_button("В меню", -0.20, self.game.return_to_menu, tint=rgb(92, 52, 52))
        self.set_visible(True)

    def show_saves(self, mode, origin):
        self.screen = "saves"
        self.save_mode = mode
        self.origin = origin
        self.game.state.mode = "saves"
        self.park_widgets()
        self.title.text = "Сохранения"
        self.subtitle.text = "Выберите слот" if mode == "load" else "Куда записать поход"
        self.note.text = "Пустой слот можно занять новым сохранением." if mode == "save" else "Нажмите на слот, чтобы продолжить путь."
        for index in range(1, SLOT_COUNT + 1):
            info = slot_info(index)
            y = 0.12 - (index - 1) * 0.12
            if info:
                label = f"Слот {index}   {info['quest_title']}   ур. {info['level']}"
                if info.get("saved_at"):
                    label = f"{label}   {info['saved_at']}"
            else:
                label = f"Слот {index}   пусто"
            self.add_button(label, y, lambda slot=index: self.use_slot(slot), scale=(0.46, 0.09))
            if info:
                self.add_button("Стереть", y, lambda slot=index: self.erase_slot(slot), x=0.02, scale=(0.16, 0.07), tint=rgb(92, 52, 52))
        self.add_button("Назад", -0.28, self.go_back)
        self.set_visible(True)

    def show_settings(self, origin):
        self.screen = "settings"
        self.origin = origin
        self.game.state.mode = "settings"
        self.park_widgets()
        settings = self.game.settings
        self.title.text = "Настройки"
        self.subtitle.text = "Управление и окно"
        self.note.text = "Настройки сохраняются сами."
        sens = settings["mouse_sens"]
        self.add_button(f"Мышь: {sens:.1f}", 0.12, lambda: None, scale=(0.28, 0.07), tint=rgb(36, 44, 54))
        self.add_button("-", 0.12, lambda: self.change_sens(-0.2), x=-0.64, scale=(0.08, 0.07))
        self.add_button("+", 0.12, lambda: self.change_sens(0.2), x=-0.20, scale=(0.08, 0.07))
        invert = "вкл" if settings["invert_y"] else "выкл"
        self.add_button(f"Инверсия мыши: {invert}", 0.00, self.toggle_invert)
        full = "вкл" if settings["fullscreen"] else "выкл"
        self.add_button(f"Полный экран: {full}", -0.12, self.toggle_fullscreen)
        self.add_button("Назад", -0.26, self.go_back)
        self.set_visible(True)

    def use_slot(self, slot):
        if self.save_mode == "save":
            self.game.save_to_slot(slot)
            self.show_saves("save", self.origin)
            self.note.text = f"Поход записан в слот {slot}."
            return
        if slot_info(slot) is None:
            self.note.text = "Этот слот пуст."
            return
        self.game.load_from_slot(slot)

    def erase_slot(self, slot):
        delete_slot(slot)
        self.show_saves(self.save_mode, self.origin)
        self.note.text = f"Слот {slot} очищен."

    def change_sens(self, delta):
        value = round(self.game.settings["mouse_sens"] + delta, 1)
        self.game.apply_settings({"mouse_sens": value})
        self.show_settings(self.origin)

    def toggle_invert(self):
        self.game.apply_settings({"invert_y": not self.game.settings["invert_y"]})
        self.show_settings(self.origin)

    def toggle_fullscreen(self):
        self.game.apply_settings({"fullscreen": not self.game.settings["fullscreen"]})
        self.show_settings(self.origin)

    def go_back(self):
        if self.origin == "pause":
            self.show_pause()
        else:
            self.show_main()

    def hide(self):
        self.set_visible(False)
