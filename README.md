# Granny Legacy — Restored Unity Source

Unity source project for **Granny Legacy**, recovered from an **IL2CPP** build and manually restored, cleaned, and fixed to compile and run in **Unity 2022.3 LTS**.

- **Restored & Fixed by:** `mirroxnedekor`
- **TikTok:** [@mirroxnedekor](https://www.tiktok.com/@mirroxnedekor)
- **Telegram:** [t.me/Kahium](https://t.me/Kahium)

---

## Project Overview

| Parameter | Details |
| :--- | :--- |
| **Unity Version** | `2022.3.62f2` (2022.3 LTS) |
| **Scripting Backend** | `IL2CPP` (`.NET Standard 2.1`) |
| **Render Pipeline** | Built-in Render Pipeline |
| **Scenes** | `Menu.unity`, `Scene.unity`, `EndScene.unity` |
| **Restored Scripts** | `283` gameplay C# classes in `Assets/Scripts/Assembly-CSharp/` |
| **Project Size** | ~1.98 GB (clean source without `Library` / cache) |

---

## What Was Done

- **IL2CPP Script Recovery:** Decompiled and restored all `283` core gameplay scripts (`AI_Granny`, `AI_Grandpa`, `AI_MomSpider`, `MobileFPS`, `MainMenu`, `SeedManager`, `PickRay`, `HandlePuzzles`, etc.) with verified fields and methods.
- **Unity 2022.3 Fixes:**
  - Fixed broken `TextMeshPro` font atlases (`m_AtlasTextures` / `TMP_Settings` / Shop UI arrows in `Menu.unity`).
  - Fixed materials, baked lighting, and water shaders/colors.
  - Cleaned up AssetRipper leftovers (`AuxiliaryFiles`, `Library`, `Temp`, `Logs`, `UserSettings`) and verified `0` broken `.meta` files or missing script GUIDs.

---

## How to Open & Build

1. Clone this repository (or download the archive from **Releases**).
2. Install **Unity 2022.3.62f2** (or another `2022.3 LTS` patch) in **Unity Hub** with **Windows Build Support (IL2CPP)**.
3. Add the `ExportedProject` folder in Unity Hub and open it.
   > *Note: The first launch will rebuild the Library/ folder (takes a few minutes).*
4. Open `Assets/1_Scenes/Menu.unity` to test in Editor, or build via `File -> Build Settings`.

---

<details>
<summary><b>Русская версия (Описание и запуск)</b></summary>

### О проекте
Восстановленный из **IL2CPP** билда исходный проект **Granny Legacy** на **Unity 2022.3.62f2**. Все `283` игровых скрипта в `Assets/Scripts/Assembly-CSharp/` восстановлены и приведены в рабочее состояние для компиляции и сборки.

### Что исправлено
- Восстановлены и пофикшены скрипты из IL2CPP (включая ИИ, управление, магазин, пазлы, систему сидов).
- Починены шрифты `TextMeshPro` (`m_AtlasTextures`, стрелки в магазине в `Menu.unity`).
- Пофикшены материалы, освещение и цвет воды.
- Удалён весь мусор от AssetRipper и локальный кэш (`Library`, `Temp`, `Logs`, `UserSettings`), проверена целостность всех `.meta`.

### Как открыть
1. Скачай репозиторий.
2. Открой папку проекта в **Unity Hub** на версии **Unity 2022.3.62f2** (с модулем **Windows Build Support (IL2CPP)**).
3. Дождись первого импорта ассетов (`Library/` сгенерируется сама).
4. Открой сцену `Assets/1_Scenes/Menu.unity` и жми **Play**, либо собирай билд через `File -> Build Settings`.

- **Автор восстановления:** `mirroxnedekor` (TikTok: `@mirroxnedekor`)
- **Telegram канал:** [t.me/Kahium](https://t.me/Kahium)

</details>

---

## Disclaimer

This repository is shared for **educational, preservation, and modding purposes only**. All original game assets, characters, and concepts belong to their respective owners.
