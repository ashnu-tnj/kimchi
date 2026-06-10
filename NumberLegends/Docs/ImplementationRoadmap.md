# Implementation Roadmap

This repository contains the full C# gameplay layer for Number Legends: The Rise
of 67. The systems are data-driven (ScriptableObjects) and event-driven
(`GameEvents`), so the remaining work is primarily content authoring inside the
Unity editor.

## Phase 1 — Project bring-up (code complete in this repo)

- [x] Package manifest: URP, Cinemachine, Addressables, Shader Graph, Input System
- [x] Game state machine (`GameManager`): cinematic → playing → level-up choice →
      transformation → boss → victory/defeat
- [x] One-finger drag input with mouse fallback for editor testing
- [x] Player movement, stats, automatic attacks
- [x] Evolution system with the canonical path 1 → 2 → 5 → 10 → 20 → 35 → 50 → 67
- [x] All eight stage abilities plus 67's Ultimate Shield and Time Slow
- [x] Enemy AI, wave spawner, 3-phase boss framework
- [x] XP gems with magnet pickup, level-ups, upgrade choices
- [x] Currencies (coins/gems/upgrade points) and permanent upgrades
- [x] Companion (pet) system: Dragon, Bee, Owl, Cloud, Robot
- [x] World definitions for all five worlds
- [x] Opening cinematic and legendary transformation sequencers
- [x] Dynamic layered music controller
- [x] Camera shake / VFX hooks
- [x] Skin system (cosmetic only, no pay-to-win)
- [x] Save system (local, no account required — child-safe)

## Phase 2 — Unity editor work (requires the editor and art/audio assets)

- [ ] Create the URP renderer assets and quality tiers for mid-range Android
- [ ] Author ScriptableObject assets: 8 evolution stages, 5 worlds, upgrade pool,
      5 companions, 6 skins
- [ ] Build the five world scenes plus the main menu and the opening-cinematic
      Timeline
- [ ] Import Spine runtimes (licensed separately) and rig the Number Heroes
- [ ] Shader Graph materials: golden aura, energy trails, ground glow, hit flash
- [ ] Particle systems for XP pickup, evolutions, boss spawns, ultimates
- [ ] Cinemachine cameras: gameplay follow, boss intro zoom, transformation zoom
- [ ] Record/commission narrator VO and the dynamic music stems
- [ ] Wire Addressables groups per world for fast loading

## Phase 3 — Content & balancing

- [ ] Tune XP curves so an evolution or unlock lands every few minutes
- [ ] Boss phase tuning (phase 2 at 66% HP, desperation at 33% by default)
- [ ] Companion drop schedule and skin unlock conditions
- [ ] Device performance pass: 60 FPS on mid-range Android, battery profiling

## Phase 4 — Polish & release

- [ ] Ending cinematic and credits
- [ ] Localization of the (minimal) text
- [ ] Store assets, age-appropriate rating submissions, privacy review
