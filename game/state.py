# -*- coding: utf-8 -*-
from __future__ import annotations


class GameState:
    def __init__(self, data):
        hero = data["heroes"]["player"]
        self.data = data
        self.flags = set()
        self.items = []
        self.quest_id = "gather_party"
        self.level = 1
        self.xp = 0
        self.xp_next = 50
        self.max_hp = hero["hp"]
        self.hp = hero["hp"]
        self.max_mana = hero["mana"]
        self.mana = hero["mana"]
        self.melee = hero["melee"]
        self.magic = hero["magic"]
        self.mode = "menu"
        self.chapter_done = False
        self.money = 0
        self.message = "Глава I. Подготовка. В гараже поговорите с Хурой и Адрианом."

    def to_dict(self):
        return {
            "flags": sorted(self.flags),
            "items": list(self.items),
            "quest_id": self.quest_id,
            "level": self.level,
            "xp": self.xp,
            "xp_next": self.xp_next,
            "max_hp": self.max_hp,
            "hp": self.hp,
            "max_mana": self.max_mana,
            "mana": self.mana,
            "melee": self.melee,
            "magic": self.magic,
            "chapter_done": self.chapter_done,
            "money": self.money,
            "message": self.message,
        }

    def load_dict(self, data):
        self.flags = set(data.get("flags", []))
        self.items = list(data.get("items", []))
        self.quest_id = data.get("quest_id", "gather_party")
        self.level = int(data.get("level", 1))
        self.xp = int(data.get("xp", 0))
        self.xp_next = int(data.get("xp_next", 50))
        self.max_hp = float(data.get("max_hp", self.max_hp))
        self.hp = float(data.get("hp", self.max_hp))
        self.max_mana = float(data.get("max_mana", self.max_mana))
        self.mana = float(data.get("mana", self.max_mana))
        self.melee = float(data.get("melee", self.melee))
        self.magic = float(data.get("magic", self.magic))
        self.chapter_done = bool(data.get("chapter_done", False))
        self.money = int(data.get("money", 0))
        self.message = data.get("message", self.message)
        self.mode = "play"

    def has(self, flag):
        return flag in self.flags

    def add_flag(self, flag):
        if flag:
            self.flags.add(flag)

    def add_item(self, item_id):
        if item_id and item_id not in self.items:
            self.items.append(item_id)
            if item_id == "ash_blade":
                self.melee += 6
            if item_id == "ether_crystal":
                self.magic += 8
                self.max_mana += 15
                self.mana = self.max_mana

    def party_ready(self):
        return self.has("talk_council")

    def supplies_ready(self):
        return "travel_pack" in self.items and self.has("talk_council")

    def gate_open(self):
        return self.has("talk_marta")

    def quest(self):
        for quest in self.data["quests"]:
            if quest["id"] == self.quest_id:
                return quest
        return self.data["quests"][-1]

    def refresh_quest(self):
        if self.quest_id == "gather_party" and self.has("talk_hura_packed") and self.has("talk_adrian"):
            self.quest_id = "supplies"
            self.message = "Сборы закрыты. В семь вечера сядьте за стол с Хурой или Адрианом."
        if self.quest_id == "supplies" and self.has("talk_council"):
            self.quest_id = "leave_town"
            self.message = "Совет решил идти на рассвете. Утром друзья встречаются на главной площади."
        if self.quest_id == "leave_town" and self.has("left_town"):
            self.quest_id = "road_fight"
            self.message = "Вы на северном тракте. Держитесь вместе и отбейте нападения."
        if self.quest_id == "road_fight" and self.has("road_clear"):
            self.quest_id = "reach_minhaus"
            self.message = "Тракт свободен. Перейдите мост и найдите смотрителя Миньхауса."
        if self.quest_id == "reach_minhaus" and self.has("talk_warden"):
            self.quest_id = "chapter_done"
            self.chapter_done = True
            self.message = "Глава I пройдена. В Миньхаусе найдите лавочника оберегов."
        if self.quest_id == "chapter_done" and self.has("met_seller"):
            self.quest_id = "buy_charms"
            self.message = "Купите обереги и идите к тропе в могучий лес, восточнее замка."
        if self.quest_id == "buy_charms" and "grom_charm" in self.items:
            self.quest_id = "mighty_forest"
            self.message = "Обереги при вас. Тропа в лес начинается восточнее замка."
        if self.quest_id == "mighty_forest" and self.has("grom_pass"):
            self.quest_id = "fate_bridge"
            self.message = "Гром пропустил отряд. Идите к мосту судеб."
        if self.quest_id == "fate_bridge" and self.has("reached_bridge"):
            self.quest_id = "chapter3_done"
            self.message = "Глава III пройдена. Мост судеб открыт."

    def gain_xp(self, amount):
        self.xp += amount
        leveled = False
        while self.xp >= self.xp_next:
            self.xp -= self.xp_next
            self.level += 1
            self.xp_next = int(self.xp_next * 1.35)
            self.max_hp += 18
            self.max_mana += 10
            self.hp = self.max_hp
            self.mana = self.max_mana
            self.melee += 2
            self.magic += 3
            leveled = True
        return leveled

    def hurt(self, amount):
        self.hp = max(0, self.hp - amount)
        return self.hp <= 0

    def heal(self, amount):
        self.hp = min(self.max_hp, self.hp + amount)

    def spend_mana(self, amount):
        if self.mana < amount:
            return False
        self.mana -= amount
        return True

    def regen(self, dt):
        if self.hp > 0:
            self.mana = min(self.max_mana, self.mana + 6 * dt)
