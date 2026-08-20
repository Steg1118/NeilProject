# NeilProject — Design Doc

> Living design doc. Written for future AI assistants and collaborators to get oriented fast — what the game *is*, what's actually built, and where it's headed. Update this when systems change meaningfully; don't let it rot into fiction.

## One-liner

A top-down 2D survival horror game about **Neil**, exploring an infinitely generating world with a gun, a flashlight, and a leveling system, looking for structures, NPCs, and answers. Long-term arc: grow from "survive and explore" into a Minecraft-style progression toward a findable *end*, and eventually (far down the line) into an RPG survival-crafting game where you can build and place things to grow a settlement.

## Vibe / tone

Suburban wasteland, not fantasy dungeon. Reference points from the actual asset set: gas stations, stop signs, streetlights, trash cans, houses, a village. It's unsettling but has charm — the death screen instantiates a "laughing cat" (`laughcat.prefab`) over the player, which is more darkly funny than grim. Aim to keep that tension: genuinely tense exploration and combat, undercut by a wink of absurdity. Not gore-horror, not cozy — somewhere between "abandoned town at 3am" and "a game that's in on its own joke."

## Player character

Neil. Top-down sprite with directional movement/aim, holds either a **gun** or a **flashlight** (toggle with `F`), has a **dance** button (`G`) — the kind of detail that reinforces the "charming despite the horror" tone rather than a pure survival sim.

## Current state — what's actually implemented

This section describes the game *as it exists in code today* (see `Assets/Scripts/`), not the aspiration. Treat anything not listed here as not built yet.

### Core loop (implemented)
- Walk an open 2D world (`Game.unity`) as Neil, aim independently of movement (`Horizontalalt`/`Verticalalt` input axes drive gun/flashlight facing, `Horizontal`/`Vertical` drive movement — twin-stick style).
- Shoot enemies (`GunMovement.cs` raycasts in one of 4 cardinal directions, hits `shootable`/`reactable` layers), or interact with the world via the flashlight (`flashlightbehavior.cs`, same 4-direction facing system).
- Enemies (`enemybehavior.cs`) wander when far from the player and chase/flee within `reactionRange`; on death they drop XP that scales with player level (`level * 2` added to a base drop).
- Player has health, stamina (drains on sprint, regens otherwise), ammo (`ammoCount` loaded / `ammoStored` reserve, reload via `R`), and XP/leveling (`PlayerMovement.cs`).
- Leveling currently drives **4 upgrade tracks**, each with its own counter and effect, presumably chosen via a level-up UI (`levelUp` object, pauses `Time.timeScale` on level-up):
  - `PotenLevel` → `upHp()`: +5 max health, heals to full.
  - `FortLevel` → `upStamina()`: +5 max stamina, +stamina regen.
  - `PaceLevel` → `upSpeed()`: +movement/sprint speed.
  - `DetecLevel` → `upDetec()`: +flashlight radius/intensity, +item droprate.
  - `TechLevel` (via `GunMovement.upGunCap()`, not player-driven yet) → +ammo capacity, +damage.
- Death: health ≤ 0 shows a death screen and freezes time (no respawn/restart flow wired yet beyond that).
- Day/night or global time exists as a stub (`TimeManagment.cs` just resets `Time.timeScale = 1` on scene start) — not an actual cycle yet.

### World generation (implemented, chunk-based)
- `instantiatedecor.cs` is the world generator: the world is divided into square chunks of size `spawnRadius` (min 30) centered around a moving cursor (`currPos`) that jumps a full chunk-width whenever the player nears the edge of the currently-loaded chunk. Only ever tracks one axis of movement at a time (whichever of dx/dy from `currPos` is larger), so it's a 4-directional (not 8-directional) chunk walk.
- Decor/props (trees, rocks, gas stations, streetlights, etc.) spawn per chunk from a configurable `ChunkSpawnInfo` list — count, spacing (`Physics2D.OverlapCircle` to avoid overlap), and percentage chance per prop type. Currently only one chunk "seed" (`ChunkList[0]`) is used; multiple biome/chunk types are stubbed out (`WIP` comment) but not implemented.
- Each generated chunk's prop layout is recorded as a `ChunkData` (list of `PrefabData`: prefab name + position). When the player revisits a chunk, `IsNeworOldChunk` checks whether it's already in `usedTiles` or in the save file, and either regenerates a fresh chunk, re-instantiates the saved layout (`ChunkSaveLoadManager.LoadChunk`, which loads prefabs by name via `Resources.Load`), or does nothing.
- Separately, `instantiateOvertime.cs` continuously spawns things (e.g. ammo pickups) in a radius around the player on a timer, optionally scaled by the player's `droprate` stat — this is the loot/pickup drip, distinct from the structural world-gen above.

### Persistence & structures / interiors (rearchitected)
The original approach here — serialize the whole world (player stats, position, every spawned decor prefab) to JSON on every door transition and reconstruct it on scene load — was broken (`WorldData.json` was written but never read back; `Resources.Load` on non-`Resources` prefabs always returned null) and has been replaced:
- **The player persists across scenes for real now**, via `PersistentGameRoot.cs` (`DontDestroyOnLoad` on `Player`, guarded against duplicates) instead of being destroyed/rebuilt from JSON on every scene load. `SceneTransitionManager.cs` is the persistent singleton that drives entering/leaving a structure: it hides the overworld scene's root objects (not destroying anything — decor, enemies, chunk state all just sit there inactive) and shows the interior, or vice versa.
- **Interiors are procedurally generated, not hand-authored scenes.** `InteriorKind.cs` (a `ScriptableObject`) defines a building archetype's room-size range, floor/wall/prop prefab palette, and exit-door prefab — new archetypes (gas station, shop, ...) are new assets, not new code. `InteriorGenerator.cs` builds a room from a `(kind, seed)` pair, isolating `UnityEngine.Random` state so the same seed always reproduces the same layout regardless of what else is happening in the game. `InteriorInstanceRegistry.cs` generates a door's interior once, on first use, caches the live `GameObject` for the rest of the session, and persists just the small int seed per door (`DoorSeeds.json`, written immediately on first generation) so revisiting the same door — even after a full relaunch — reproduces the identical interior without saving any layout data.
- Doors (`doorToScript.cs`) raycast for the player and, on `E`, either generate/reuse the `InteriorKind` interior for that door (`doorId` pairs an entry door with its generated space) or exit back to the overworld — no scene loading involved for either direction. Return doors are placed automatically by the generator; only entry doors need an `InteriorKind` set by hand.
- `house1.unity` is kept around unused, as a visual reference for building out the first `InteriorKind`'s prefab palette (floor/wall/prop pieces don't exist as standalone prefabs yet — this is the near-term blocker, see Roadmap).
- Full save-to-disk (player stats + position) is now a separate, explicit, optional feature (`SaveData.cs`/`SaveLoadManager.cs`, wired to the scene's save/load test buttons) using `Application.persistentDataPath` — not tied to scene transitions at all anymore.

### NPCs
Not implemented yet in code (no NPC dialogue/AI scripts exist). The design intent (below) is npcs that randomly spawn and gate story progress — this is aspirational, not built.

### Scenes
- `opening.unity` — presumably title/menu (`loadscenegame.cs` just loads it, likely used as a "return to menu"/restart hook).
- `Game.unity` — the infinite exterior world.
- `house1.unity` — the one interior so far.

## Design pillars

These are the values to weigh new features against, not a spec:

1. **Infinite and explorable, not infinite and empty.** Chunk generation should keep producing reasons to walk further — structures, loot, encounters — not just repeat the same three prop types forever.
2. **Charm cuts the horror.** Absurd or funny beats (dancing, the laughing cat death screen) should stay in the game as tonal ballast, not get "polished out" as the systems get more serious.
3. **There is an end.** Unlike a pure roguelite/idle-infinite game, progression should be *findable* — Minecraft's structure (infinite world, but a real ending reachable through knowledge/exploration/specific NPCs and items) is the explicit reference point, not "infinite grind with no destination."
4. **Systems before scope.** Crafting/building/settlements is an explicit long-term stretch goal, not a near-term one — don't let it pull design effort away from finishing exploration, structures, and the save system first.

## Roadmap

Ordered roughly by how the user described priority; not commitments, and not all mutually exclusive in-flight.

### Near term
- **Build out the first `InteriorKind` content.** The procedural interior system (`InteriorKind`/`InteriorGenerator`/`InteriorInstanceRegistry`) is built but has no real floor/wall/prop prefabs plugged in yet — no such prefabs exist standalone in the project (see `house1.unity` for visual reference). Making a "House" `InteriorKind` asset with real pieces, plus a `GasStation` kind (there's already `gas station_0/1.prefab` art), is the concrete next step.
- **More explorable structures.** More `InteriorKind` archetypes, more variety in what a door can lead to, and structures worth finding — loot, story beats, danger.
- **Flesh out leveling.** Current 4-5 stat tracks (health/stamina/speed/detection/gun) work but are just numeric bumps; consider whether leveling should start gating *content* (new areas, new structure types, new NPCs) rather than only stats.

### Mid term
- **NPCs.** Randomly-spawned NPCs in the world/structures that carry dialogue, quests, or lore fragments — the intended mechanism for gating progress toward "the end," Minecraft-style (you don't grind to the end, you *find* your way there).
- **A real day/night or world-state cycle**, if it serves exploration/horror pacing (currently just a stub).
- **Multiple chunk/biome types** — the hook already exists in `instantiatedecor.ChunkList` (currently hardcoded to index 0) and just needs content.

### Long term / stretch
- **RPG survival-crafting layer.** Gather resources, craft, and place buildable objects to grow a settlement. This is explicitly the furthest-out goal per the user — don't scope current systems work around it, but keep it in mind (e.g., prefer data-driven prop/structure definitions now, since "player-placed prefab" is a natural extension of "world-gen-placed prefab").

## Quick reference — scripts and what they own

| Script | Owns |
|---|---|
| `PlayerMovement.cs` | Player stats (health/stamina/XP/level/ammo), movement input, sprint/reload speed selection, item-switch |
| `PlayerHealth.cs` | Damage on collision, hurt flash, health UI, death screen trigger |
| `PlayerLeveling.cs` | XP/level-up flow, the four `upX()` stat effects |
| `GunMovement.cs` | Gun aim/facing, shooting, reload (delegates the movement-speed penalty to `PlayerMovement.TriggerReloadSlow`), camera shake, ammo capacity upgrade |
| `flashlightbehavior.cs` | Flashlight aim/facing/light positioning |
| `enemybehavior.cs` | Enemy wander/chase AI, taking damage, death, XP drop (scales with player level) |
| `instantiatedecor.cs` | Chunk-based infinite world generation, chunk cursor tracking, prop spawning (in-memory `usedTiles` only, no longer JSON-backed) |
| `instantiateOvertime.cs` | Timed radius-based spawning around the player (loot drip) |
| `PersistentGameRoot.cs` | `DontDestroyOnLoad` singleton keeping `Player` (+ assigned roots) alive across scene loads |
| `SceneTransitionManager.cs` | Persistent singleton driving door transitions: hide overworld / show generated interior, or vice versa |
| `InteriorKind.cs` | `ScriptableObject`: one building archetype's generation parameters (room size, prefab palette) |
| `InteriorGenerator.cs` | Builds a room `GameObject` from an `InteriorKind` + seed, with isolated RNG for reproducibility |
| `InteriorInstanceRegistry.cs` | Per-door generated-interior cache + `DoorSeeds.json` persistence (seed only, not layout) |
| `DoorRegistry.cs` / `InteriorSpawnPoint.cs` | doorId → exterior/interior world position bookkeeping for placing the player on a transition |
| `SaveData.cs` / `SaveLoadManager.cs` | Explicit, optional save-to-disk of player stats + position (`Application.persistentDataPath`) |
| `doorToScript.cs` | Structure entry: detects player via raycast, generates/reuses that door's interior or exits back to the overworld |
| `loadscenegame.cs` | Loads the `opening` scene (menu/restart) |
| `TimeManagment.cs` | Resets `Time.timeScale` on scene load (stub for a future time system) |
| `UI.cs` / `LevelUI.cs` / `AmmoUi.cs` | Inventory toggle, level display, ammo display |
| `ammobox.cs` | Ammo pickup collectible |
| `layerorder.cs` | Y-sort sprite draw order relative to player (2D depth fake-out) |
| `backgroundextender.cs` | Grows the background sprite/collider as the player approaches its edge |
| `SparkManager.cs` | Timed self-destruct for VFX (spark/impact particles) |

## Known rough edges worth flagging to a fresh contributor

- No `InteriorKind` assets exist yet — doors have a `doorId` but no `interiorKind` assigned, so entering a structure will null-ref until at least one archetype (with real floor/wall/prop prefabs) is authored.
- `instantiatedecor`'s chunk walk only reacts to whichever axis (x or y) the player has moved further along since the last chunk shift, and always shifts a full `spawnRadius * 2` — diagonal movement across a chunk corner isn't specially handled, and multiple chunk "seeds" (biomes) are wired for but not used (`ChunkList[j]` with `j` hardcoded to 0).
- No NPCs exist in code yet — anything about NPC-gated progression is design intent, not implementation.
- No death/respawn flow beyond freezing time on the death screen — no restart-from-checkpoint wiring visible yet.
- Only one door (`house`, in `Game.unity`) has a `doorId` set so far; any future doors need one assigned before they'll work with `SceneTransitionManager`.
