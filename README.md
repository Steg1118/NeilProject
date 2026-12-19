# NeilProject

A top-down 2D survival horror game in Unity 6 (C#, URP). You play Neil, exploring an infinitely generating suburban wasteland with a gun, a flashlight and a leveling system. It aims to be tense, but with a sense of humor: the death screen is a laughing cat.

> Work in progress. See [`DESIGN.md`](DESIGN.md) for the full design doc: what is built, the design pillars and the roadmap.

## Technical highlights

- **Infinite chunk-based world generation.** The world is split into square chunks that generate as the player approaches. Props are placed per chunk from weighted spawn tables, with overlap rejection (`Physics2D.OverlapCircle`), and chunks you visit are saved so they come back the same.
- **Seeded, reproducible procedural interiors.** Building types are data-driven `ScriptableObject`s (`InteriorKind`). `InteriorGenerator` builds a room from a `(kind, seed)` pair with isolated RNG state. Only the integer seed for each door is saved, so an interior is identical after a relaunch without storing its layout.
- **Interior transitions without loading a new scene.** A persistent `SceneTransitionManager` hides the overworld's root objects and shows the generated interior (and the reverse), so world state is never torn down and rebuilt.
- **RPG-style progression.** XP drops scale with player level and feed upgrade tracks for health, stamina, speed and detection. Ammo/reload, stamina-based sprinting and twin-stick aiming (move and aim independently).
- **Inventory UI** with drag-and-drop slots, a pause menu, save/load of player state to `Application.persistentDataPath`, and Y-sorted sprite depth.

## Controls

| Action | Input |
|---|---|
| Move / Aim | Movement axes / alternate aim axes (twin-stick) |
| Toggle gun ↔ flashlight | `F` |
| Reload | `R` |
| Interact (doors) | `E` |
| Dance | `G` |

## Running it

1. Open the project in **Unity 6000.3.4f1** (or a compatible Unity 6 version).
2. Open `Assets/Resources/Scenes/opening.unity` (title) or `Assets/Resources/Scenes/Game.unity` (overworld) and press Play.

## Code map

All gameplay code is in [`Assets/Scripts/`](Assets/Scripts). The table at the end of `DESIGN.md` lists each script and the system it owns.
