<div align="center">

  <h1>🧱 Blockland Mod Collection</h1>

  <p><strong>A curated suite of modern, high-performance add-ons, weapons, playertypes, environments, and core frameworks for Blockland.</strong></p>

  <p>
    <img src="https://img.shields.io/badge/Status-Active-2ea44f.svg" alt="Status" />
    <img src="https://img.shields.io/badge/License-GPLv3-blue.svg" alt="License: GPLv3" />
    <img src="https://img.shields.io/badge/Game-Blockland%20v21%2B-ff69b4.svg" alt="Blockland v21+" />
  </p>

  <p>
    <a href="#overview">Overview</a> •
    <a href="#mod-catalog">Mod Catalog</a> •
    <a href="#installation--setup">Installation</a> •
    <a href="#technologies--pipeline">Technologies</a> •
    <a href="#heritage--attribution">Attribution</a> •
    <a href="HISTORY.md">History</a> •
    <a href="#license">License</a>
  </p>

</div>

---

## Overview

Welcome to the **Blockland Mod Collection**, maintained by **Fooly-Cooly**. This repository houses open-source modifications, interactive gameplay mechanics, weapons, player avatars, and map environments crafted for [Blockland](https://blockland.us) (Torque Game Engine).

Each add-on in this collection is engineered for modern Blockland (v21+) with strict attention to engine constraints, collision accuracy, and backward-compatibility.

---

## Mod Catalog

### ⚙️ Core Systems & Frameworks
| Add-On | Type | Description |
| :--- | :--- | :--- |
| **`System_FFC`** | System | The core Fooly-Cooly framework. Centralizes avatar transformation commands (`/form`, `/head`, `/orb`), camera mounting routines, and public plugin registries. |
| **`FFC_AdminOrb`** | Content Plugin | Admin camera customizer featuring rainbow particle rings and custom camera emitters. |
| **`FFC_Hats`** | Content Plugin | Collection of 3D wearable headwear and masks (Majora's Mask, Koopa Shell, Pedobear, Skull, Ghost, Bird Beak). |
| **`FFC_PlayerForms`** | Content Plugin | Morphable custom player armors and rigs (playable Dog, Monkey, and Horse avatars with complete animation suites). |

### 🗺️ Maps & Environments
| Add-On | Type | Description |
| :--- | :--- | :--- |
| **`StaticMap_Bedroom_Vanilla`** | Static Map | The authentic 2004 Blockland Alpha vanilla Bedroom interior ported to modern Blockland v21+ as an optimized 3D DTS shape with contoured collision and `System_StaticMaps` support. |

### ⚔️ Weapons & Armaments
| Add-On | Type | Description |
| :--- | :--- | :--- |
| **`Weapon_Banana`** | Weapon | Edible/throwable physics projectile banana with custom animations and humorous impact mechanics. |
| **`Weapon_DSmileyBall`** | Weapon | Dynamic bouncing projectile smiley ball weapon. |
| **`Weapon_GravityGun`** | Weapon | Physics manipulation tool capable of picking up, holding, and launching objects and players. |
| **`Weapon_Tetsaiga`** | Weapon | Melee anime greatsword featuring custom swing threads, particle slashes, and impact shockwaves. |
| **`Weapon_VaryingMinigun`** | Weapon | Multi-stage spinning heavy minigun with spin-up cycles and dynamic rate-of-fire scaling. |

### 🪂 Items & Gadgets
| Add-On | Type | Description |
| :--- | :--- | :--- |
| **`Item_FlyingCap`** | Item | Wearable propeller cap enabling controlled vertical lift and gliding physics. |
| **`Item_Parachute`** | Item | Deployable canopy that arrests terminal velocity for safe high-altitude descent. |

### 👤 Playertypes & Avatars
| Add-On | Type | Description |
| :--- | :--- | :--- |
| **`Player_Female`** | Player Model | Custom female minifig player model with tailored proportions and complete animations. |

### 🔧 Tools, Events & Extensions
| Add-On | Type | Description |
| :--- | :--- | :--- |
| **`Event_setPlayerTransform`** | VCE / Events | Server event brick action allowing builders to teleport players with directional orientation and yaw support. |
| **`Colorset_FoolyCooly`** | Colorset | Custom 64-color palette designed for building vibrancy, structural contrast, and vehicle skins. |
| **`Client_SceneEditor`** | Client Utility | Client-side visual tool for inspecting and manipulating in-game scene objects and transforms. |

---

## Installation & Setup

Blockland discovers add-ons located in your user `Add-Ons` directory:
```
<Blockland Directory>/Add-Ons/
```

### Option A: Directory Symlinks / Junctions (Recommended for Development)
Link any add-on directly from this repository into your Blockland `Add-Ons` directory without copying files:
```powershell
# Windows PowerShell / CMD Junction:
mklink /J "C:\Path\To\Blockland\Add-Ons\System_FFC" "C:\Path\To\Repo\System_FFC"
mklink /J "C:\Path\To\Blockland\Add-Ons\StaticMap_Bedroom_Vanilla" "C:\Path\To\Repo\StaticMap_Bedroom_Vanilla"
```

### Option B: Zip Packaging (Standard Release)
To distribute or load as standard Blockland archives, compress the contents of an individual add-on folder into a `.zip` bearing the exact folder name:
```
Add-Ons/
  ├── System_FFC.zip
  ├── FFC_AdminOrb.zip
  └── StaticMap_Bedroom_Vanilla.zip
```

---

## Technologies & Pipeline

* **Engine:** Torque Game Engine (TGE 1.4/1.5) / Blockland v21+
* **Scripting:** TorqueScript (`.cs`, `.gui`)
* **3D Geometry & Animation:** Blender 4.2 LTS, `io_scene_dts` (Bansheerubber fork), `io_dif`
* **Formats:** Torque 3D Shapes (`.dts`), Torque Skeletal Sequences (`.dsq`), Darkstar Interiors (`.dif`)

---

## Heritage & Attribution

* **Original Bedroom Map:** Designed by **Eric Hartman** (Dec 22, 2004). Ported to DTS static shape map by **Fooly-Cooly**.
* **Blockland:** Created by **Eric "Badspot" Hartman**.
* **System_StaticMaps:** Framework by **Wrapperup**.
* **Additional Credits:** Individual add-on credits are listed inside each module's `description.txt`.

---

## License

This collection is released under the **GNU General Public License v3.0 (GPLv3)**.  
See the accompanying [LICENSE](LICENSE) file for complete terms and conditions.

---

<div align="center">
  <sub>Maintained with care by <a href="https://github.com/Fooly-Cooly">Fooly-Cooly</a></sub>
</div>
