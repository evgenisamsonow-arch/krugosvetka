# -*- coding: utf-8 -*-
from __future__ import annotations

from ursina import Entity, Text, Button, Panel, camera, color, window, rgb


def wrap_dialogue(text, width=42):
    words = str(text).split()
    if not words:
        return ""
    lines = []
    current = words[0]
    for word in words[1:]:
        trial = current + " " + word
        if len(trial) <= width:
            current = trial
        else:
            lines.append(current)
            current = word
    lines.append(current)
    return "\n".join(lines)


class GameUI:
    def __init__(self, state):
        self.state = state
        self.panel_hp = Panel(scale=(0.46, 0.18), position=(-0.58, 0.40), color=rgb(20, 24, 28, 200))
        self.hp_text = Text(text="", position=(-0.78, 0.47), origin=(-0.5, 0.5), scale=1.05)
        self.quest_panel = Panel(scale=(0.62, 0.22), position=(0.42, 0.38), color=rgb(20, 24, 28, 200))
        self.quest_text = Text(text="", position=(0.19, 0.47), origin=(-0.5, 0.5), scale=0.88, wordwrap=30)
        self.hint_bar = Panel(scale=(1.35, 0.07), position=(0, -0.46), color=rgb(16, 18, 24, 210))
        self.hint = Text(
            text="WASD — идти   мышь — камера   колесо — ближе/дальше   ЛКМ — удар   Q — магия   E — говорить   J — дневник   Esc — меню",
            position=(0, -0.46),
            origin=(0, 0),
            scale=0.85,
        )
        self.prompt = Text(text="", position=(0, -0.32), origin=(0, 0), scale=1.2, background=True, enabled=False)
        self.toast = Text(text="", position=(0, 0.28), origin=(0, 0), scale=1.15, background=True, enabled=False)
        self.toast_timer = 0

        self.dialogue_panel = Panel(scale=(1.42, 0.34), position=(0, -0.30), color=rgb(16, 18, 24, 235), enabled=False)
        self.dialogue_name = Text(text="", position=(-0.64, -0.17), origin=(-0.5, 0.5), scale=1.1, enabled=False)
        self.dialogue_line = Text(text="", position=(-0.64, -0.23), origin=(-0.5, 0.5), scale=0.92, enabled=False)
        self.dialogue_help = Text(text="E или пробел — дальше", position=(0.46, -0.44), origin=(0, 0), scale=0.82, enabled=False)
        self.dialogue_choices = Text(text="", position=(-0.64, -0.34), origin=(-0.5, 0.5), scale=0.86, enabled=False)

        self.journal_panel = Panel(scale=(1.05, 0.78), position=(0, 0), color=rgb(18, 20, 26, 235), enabled=False)
        self.journal_text = Text(text="", position=(-0.46, 0.32), origin=(-0.5, 0.5), scale=1.0, wordwrap=42, enabled=False)

        self.bag_panel = Panel(scale=(0.8, 0.62), position=(0, 0), color=rgb(18, 20, 26, 235), enabled=False)
        self.bag_text = Text(text="", position=(-0.34, 0.24), origin=(-0.5, 0.5), scale=1.05, enabled=False)

        self.title = Text(text="Кругосветка", position=(0, 0.12), origin=(0, 0), scale=2.0, background=True, enabled=False)
        self.subtitle = Text(text="Глава I. Подготовка", position=(0, 0.02), origin=(0, 0), scale=1.25, background=True, enabled=False)
        self.title_timer = 0
        self.hud_on = False
        self.set_hud(False)

        self.refresh()

    def set_cutscene(self, active):
        show_hud = self.hud_on and not active
        for item in (self.panel_hp, self.hp_text, self.quest_panel, self.quest_text):
            item.enabled = show_hud
        if active:
            self.prompt.enabled = False

    def set_hud(self, visible):
        self.hud_on = visible
        for item in (
            self.panel_hp,
            self.hp_text,
            self.quest_panel,
            self.quest_text,
            self.hint_bar,
            self.hint,
        ):
            item.enabled = visible
        if not visible:
            self.prompt.enabled = False
            self.close_dialogue()
            self.close_journal()
            self.close_bag()

    def refresh(self):
        quest = self.state.quest()
        self.hp_text.text = (
            f"Рейман  ур. {self.state.level}\n"
            f"Здоровье {int(self.state.hp)}/{self.state.max_hp}    Мана {int(self.state.mana)}/{self.state.max_mana}\n"
            f"Опыт {self.state.xp}/{self.state.xp_next}"
        )
        self.quest_text.text = quest["title"] + "\n" + wrap_dialogue(quest["goal"], 28)

    def show_prompt(self, text):
        self.prompt.enabled = bool(text)
        self.prompt.text = text or ""

    def show_toast(self, text, seconds=2.6):
        self.toast.text = text
        self.toast.enabled = True
        self.toast_timer = seconds

    def open_dialogue(self, speaker, line, choices=None):
        self.dialogue_panel.enabled = True
        self.dialogue_name.enabled = True
        self.dialogue_line.enabled = True
        self.dialogue_help.enabled = True
        self.dialogue_name.text = speaker
        self.dialogue_line.text = wrap_dialogue(line, 46)
        if choices:
            self.dialogue_panel.scale = (1.42, 0.50)
            self.dialogue_panel.position = (0, -0.24)
            self.dialogue_choices.enabled = True
            self.dialogue_choices.text = "\n".join(f"{index}. {choice['text']}" for index, choice in enumerate(choices, 1))
            self.dialogue_help.text = "1, 2 или 3 — ответ"
            self.dialogue_help.position = (0.46, -0.47)
        else:
            self.dialogue_panel.scale = (1.42, 0.34)
            self.dialogue_panel.position = (0, -0.30)
            self.dialogue_choices.enabled = False
            self.dialogue_choices.text = ""
            self.dialogue_help.text = "E или пробел — дальше"
            self.dialogue_help.position = (0.46, -0.44)
        self.prompt.enabled = False
        self.hint_bar.enabled = False
        self.hint.enabled = False

    def close_dialogue(self):
        self.dialogue_panel.enabled = False
        self.dialogue_name.enabled = False
        self.dialogue_line.enabled = False
        self.dialogue_help.enabled = False
        self.dialogue_choices.enabled = False
        self.dialogue_panel.scale = (1.42, 0.34)
        self.dialogue_panel.position = (0, -0.30)
        self.dialogue_help.position = (0.46, -0.44)
        if self.hud_on:
            self.hint_bar.enabled = True
            self.hint.enabled = True

    def toggle_journal(self):
        show = not self.journal_panel.enabled
        self.journal_panel.enabled = show
        self.journal_text.enabled = show
        if show:
            self.close_bag()
            quest = self.state.quest()
            party = self.state.data["heroes"]["party"]
            friends = "\n".join(f"- {hero['name']}: {hero['role']}" for hero in party)
            items = self.state.items or ["пока пусто"]
            names = []
            for item_id in items:
                if item_id == "пока пусто":
                    names.append(item_id)
                else:
                    names.append(self.state.data["items"][item_id]["name"])
            money = f"{self.state.money:,}".replace(",", " ")
            self.journal_text.text = (
                "Дневник похода\n\n"
                f"{quest['journal']}\n\n"
                f"Сейчас: {quest['title']}\n{quest['goal']}\n\n"
                f"Отряд:\n- Рейман: главный, изобретатель\n{friends}\n\n"
                f"Деньги: {money} енг\n"
                f"Сумка: {', '.join(names)}\n\n"
                "J — закрыть дневник"
            )
        return show

    def toggle_bag(self):
        show = not self.bag_panel.enabled
        self.bag_panel.enabled = show
        self.bag_text.enabled = show
        if show:
            self.close_journal()
            if not self.state.items:
                body = "Сумка пуста."
            else:
                lines = []
                for item_id in self.state.items:
                    item = self.state.data["items"][item_id]
                    lines.append(f"{item['name']}\n{item['desc']}")
                body = "\n\n".join(lines)
            self.bag_text.text = f"Сумка\n\n{body}\n\nI — закрыть"
        return show

    def close_journal(self):
        self.journal_panel.enabled = False
        self.journal_text.enabled = False

    def close_bag(self):
        self.bag_panel.enabled = False
        self.bag_text.enabled = False

    def overlay_open(self):
        return self.journal_panel.enabled or self.bag_panel.enabled

    def update(self, dt):
        if self.toast_timer > 0:
            self.toast_timer -= dt
            if self.toast_timer <= 0:
                self.toast.enabled = False
        if self.hud_on:
            self.refresh()
