# Repository History & Project Chronology

This document chronicles the decade-long journey of the **Blockland Mod Collection**: from its origins in the golden age of Blockland modding (2015–2016), through individual repository fragmentation, to its 2026 consolidation and modernization.

---

## 1. Origins & The Golden Era (2015–2016)

In the mid-2010s, the Blockland add-on development community was in a state of rapid experimentation. While much of the community's code was written quickly and informally, a handful of developers—including **Fooly-Cooly**, **Trader**, and **Jookia**—strove to build more structured, durable systems for the game.

### June 4, 2016: The Initial Monolith
On June 4, 2016, this repository was first created under the name `Blockland`. The original repository held three of Fooly-Cooly's central projects:
* **`Script_FFC` (Fooly's Fun Commands)**: A monolithic suite bundling custom player transformations (`/dogMe`, `/monkeyMe`), wearable heads (`/majoraMe`, `/shellMe`), admin camera effects, and avatar styling commands.
* **`Script_IGO` / `Script_IGSO` (In-Game Server Operations)**: An advanced in-game administration, chat hook, and script evaluation suite (`chat_scriptdump`, `chat_exec`).
* **`Tool_Multitool`**: A Swiss-army knife building and administrative tool combining duplicators, measurers, brick erasers, and paint utilities.

---

## 2. The Great Fragmentation (Summer 2016)

As individual add-ons grew in complexity, managing multiple large projects within a single repository became unwieldy for distribution on the Blockland Forums and RTB/Glass archive systems:

* **June 5, 2016**: `Script_IGO` was extracted into its own dedicated repository.
* **August 20, 2016**: `Script_FFC` was migrated out to `Fooly-Cooly/Script_FFC`.
* **August 21, 2016**: `Event_setPlayerTransform`, `Item_RC`, and `Tool_Multitool` were moved into standalone repositories.

By late August 2016, the tracked file tree of the original repository had been cleared as each tool became independent. The repository was subsequently repurposed to host `IGSO` development before going dormant as focus shifted to other endeavors.

---

## 3. The Modernization Renaissance (November 2026)

A decade after the initial code was authored, the decision was made to bring all of Fooly-Cooly's Blockland modifications back home under one roof, establishing **`Blockland-Mods`** as a permanent, curated, and open-source archive.

### Architectural Milestones in the 2026 Overhaul

#### 1. System_FFC: Monolith to Modular Ecosystem
* **Core Decomposition**: Deconstructed the legacy `Script_FFC` into a lightweight, asset-free core framework (`System_FFC`) paired with independent content plugins (`FFC_AdminOrb`, `FFC_Hats`, `FFC_PlayerForms`).
* **Third-Party Registration APIs**: Centralized `/orb`, `/head`, `/form`, and `/normalMe` in core, enabling community developers to register custom assets without depending on first-party art packs.
* **The Camera Culling Discovery**: Uncovered the Torque Game Engine quirk where `Camera` objects cull 3D DTS meshes in third-person view due to null `mShapeInstance` pointers, refocusing the Admin Orb system strictly on particle emitter dynamics.
* **Asset Salvaging**: Salvaged dynamic rainbow particle emitters from the legacy `Script_NewOrbRE` into `FFC_AdminOrb`.

#### 2. StaticMap_Bedroom_Vanilla: Reviving Alpha Heritage
* **From 2004 DIF to Modern DTS**: Resurrected Eric Hartman's authentic December 22, 2004 Darkstar Interior (`.dif`) of the classic Bedroom and ported it to modern Blockland v21+ via Blender 4.2 LTS and `io_scene_dts`.
* **The Contoured Collision Rollback**: An early pass attempted to eliminate the engine's `> 256 collision vert/faces/edges` warning by replacing room collision with coarse axis-aligned boxes. Recognizing that coarse boxes ruined navigation around bed posts and desk cutouts, the geometry was rolled back to accurate, contoured collision hulls with planar face dissolution (`bmesh.ops.dissolve_limit`).
* **System_StaticMaps Integration**: Implemented native compatibility with Wrapperup's `System_StaticMaps` (`map.cs`, `pref.txt`), while retaining standalone fallback hooks for servers without SSM installed.

#### 3. Event_setPlayerTransform: True Compass Alignment
* **In-Engine Rotation Audit**: Audited retail Blockland spawn vectors to resolve an old yaw inversion bug, aligning East (`+1.570796` rad) and West (`-1.570796` rad) to ground-truth engine coordinates.
* **Brick Plate Math**: Replaced arbitrary offsets with exact vertical calculations based on retail brick plate units (`0.1 * brickSizeZ`).

#### 4. Repository Scaffolding & Provenance Restoration
* **Authentic 2016 Provenance**: Sanitized the author and committer identities across all 10 historical commits to `Fooly-Cooly <15135260+Fooly-Cooly@users.noreply.github.com>`, ensuring the repository's 2016 origins remain permanently visible on GitHub.
* **Branch Transition**: Retired the legacy `master` branch in favor of modern `main`.
* **Licensing Compliance**: Formally licensed the entire collection under the **GNU General Public License v3.0 (GPLv3)**, honoring Eric Hartman's foundational principle that Blockland community mods remain free and open-source.
* **Two-Tier Hygiene**: Enforced clean separation between public git tracking (`.gitignore`) and local development workspaces (`.git/info/exclude`).

---

## 4. Chronological Timeline

```
2004-12-22  • Eric Hartman builds the original bedroomVanilla.dif interior.
2015-11-27  • Fooly-Cooly creates early versions of Script_FFC and custom player armors.
2016-06-04  • Blockland repository created; initial commit of FFC, IGO, and Multi-Tool.
2016-06-05  • IGO chat hook rewrite; Script_IGO extracted to dedicated repo.
2016-08-20  • Script_FFC extracted to standalone repository.
2016-08-21  • Remaining tools extracted; repository tree emptied.
2016-2026   • Repurposed for IGSO; dormant period.
2026-11-21  • Modernization begins: Event_setPlayerTransform math overhaul.
2026-11-22  • System_FFC decoupled into core + plugins; Script_NewOrbRE salvaged.
2026-11-28  • StaticMap_Bedroom_Vanilla ported, contoured collision restored.
2026-11-29  • 2016 history sanitized; Blockland-Mods unified release on main (GPLv3).
```

---

<div align="center">
  <sub>Preserved for the Blockland community • 2016 – 2026</sub>
</div>
