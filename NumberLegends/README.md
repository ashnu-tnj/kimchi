# Number Legends: The Rise of 67

A premium-quality mobile action survival RPG for children aged 6–12. Players begin
as a tiny Number 1 and evolve through cinematic transformations into the legendary
Number 67 to save the Number Kingdom from Dark Zero.

## Project structure

```
NumberLegends/
├── Assets/
│   └── Scripts/
│       ├── Core/         GameManager, global events, save system
│       ├── Input/        One-finger drag controls
│       ├── Player/       Movement, stats, auto-attack
│       ├── Evolution/    Evolution stages (1→2→5→10→20→35→50→67), legendary transformation
│       ├── Abilities/    Dash, Magic Bolt, Shield Charge, Energy Blast, Protective Aura,
│       │                 Shockwave, Summon Drone, Legendary Beam, Ultimate Shield, Time Slow
│       ├── Combat/       Enemies, bosses (3-phase), spawning, projectiles, health
│       ├── Progression/  XP gems, level-ups, upgrade choices, currencies, permanent upgrades
│       ├── Companions/   Pet system (Dragon, Bee, Owl, Cloud, Robot)
│       ├── Worlds/       World definitions (Sunny Meadows → Kingdom of 67)
│       ├── Cinematics/   Opening cinematic sequencer
│       ├── Audio/        Dynamic layered music controller
│       ├── VFX/          Camera shake and effect hooks
│       ├── Cosmetics/    Unlockable skins (no pay-to-win)
│       └── UI/           HUD and level-up upgrade choice screen
├── Packages/
│   └── manifest.json     URP, Cinemachine, Addressables, Shader Graph, Input System
└── Docs/
    ├── PDR.md                    Product design requirements (source of truth)
    └── ImplementationRoadmap.md  Build phases and what still needs Unity-editor work
```

## Opening the project

1. Install **Unity 6** (6000.x LTS) with Android Build Support.
2. Open the `NumberLegends/` folder in Unity Hub. Unity generates `ProjectSettings/`,
   `Library/`, and `.meta` files on first import and resolves the packages listed in
   `Packages/manifest.json`.
3. Set the build target to **Android**, portrait orientation, target 60 FPS
   (`Application.targetFrameRate` is set by `GameManager`).
4. Spine runtimes are distributed separately by Esoteric Software — import the
   `spine-unity` package per their license before wiring character animations.

## Architecture notes

- **Data-driven:** evolution stages, worlds, upgrades, companions, and skins are
  `ScriptableObject` assets, so designers can tune the game without code changes.
- **Event-driven:** systems communicate through `GameEvents` (a static event hub),
  keeping gameplay, UI, audio, and VFX decoupled.
- **One-finger input:** `DragInputController` works with both touch and mouse
  (mouse for in-editor testing); attacks are fully automatic.
- **Child-safe by design:** no reading-heavy mechanics, no pay-to-win — cosmetics
  and upgrades are earned with in-game currency only.

See `Docs/ImplementationRoadmap.md` for the content/asset work (scenes, Spine rigs,
VFX graphs, music stems) that must happen inside the Unity editor.
