# StaticMap_Bedroom_Vanilla: Technical Architecture & System Guide

This document records the architectural findings, engine constraints, and technical design for porting the classic Blockland Darkstar Interior (`.dif`) vanilla Bedroom map into modern 3D shapes (`.dts`) compatible with modern Blockland (v21+), Wrapperup's `System_StaticMaps`, and legacy engines.

---

## 1. Engine Evolution & System Integration

### From Alpha DIF to Modern Static Map
* **Alpha / Pre-v21 Blockland (2004–2011)**:
  Loaded as a Darkstar Interior (`.dif`) compiled BSP geometry declared as an `InteriorInstance` in `.mis` mission files (e.g., `bedroomVanilla.mis`).
* **Modern Blockland (v21+ / Retail)**:
  Badspot deprecated the `.dif` interior rendering engine. Custom non-brick map environments must be loaded as 3D DTS models (`TSStatic` or `StaticShape`).
* **System_StaticMaps (Wrapperup)**:
  A community framework that enables in-game runtime map swapping without server restarts.
  `StaticMap_Bedroom_Vanilla` implements full native compatibility with `System_StaticMaps` while preserving standalone and legacy fallback support.

---

## 2. System_StaticMaps Contract & Dual-Mode Architecture

### The StaticMap Standard Contract
To be discovered and loaded by `System_StaticMaps`:
1. **Directory Naming**: Must match `Add-Ons/StaticMap_<Name>` (e.g., `StaticMap_Bedroom_Vanilla`).
2. **`description.txt`**: Contains metadata parsed by `SSM_buildShapeList()`.
3. **`pref.txt`**: Supplies runtime preferences:
   ```
   SpawnPosition 83.3861 -94.3676 287.448
   UseClock 0
   ```
   When loaded, `SSM_ParsePrefs` repositions `PlayerDropPoints.getObject(0)` directly onto the bed.
4. **`map.cs`**: Instantiates the map geometry inside `SSM_MapGroup`:
   ```torque
   new ScriptGroup(SSM_MapGroup) {
      new StaticShape(BedroomVanilla) {
         position = "84.1401 -113.78 348.812";
         rotation = "0 0 -1 90";
         scale = "1 1 1";
         dataBlock = "StaticMap_BedroomVanillaData";
         canSetIFLs = "0";
      };
   };
   ```
5. **`server.cs`**: Declares the `StaticShapeData` datablock:
   ```torque
   datablock StaticShapeData(StaticMap_BedroomVanillaData)
   {
      shapeFile = "./bedroomVanilla.dts";
   };
   ```

### Dual-Mode Standalone Fallback
In addition to the SSM contract, `server.cs` includes proactive lifecycle guards:
* If `System_StaticMaps` is enabled, SSM manages loading/unloading via GUI or `/ssm_loadMap`.
* If `System_StaticMaps` is absent, `server.cs` automatically hooks `GameConnection::autoAdminCheck` to spawn the room and drop points seamlessly.
* Server administrators can also manually trigger `/loadBedroom` and `/clearBedroom`.
* If a legacy `.dif` interior was already loaded (e.g., pre-v21 mission file), geometry spawning is safely bypassed to prevent overlapping duplicates.

---

## 3. Collision Mesh Architecture: Contoured Precision vs. Simplification

### The Problem with Coarse Bounding Boxes
An earlier attempt to eliminate the engine console warning simplified the collision mesh into axis-aligned bounding boxes (`Col-Floor`, `Col-Walls`, `Col-Desk`, `Col-Bed`, `Col-Dresser`). While reducing triangle counts, this introduced massive inaccuracies: players hit invisible barriers around desk cutouts, could not navigate bed posts or mattress contours, and experienced floating collision above detailed surfaces.

### Restoring Contoured Collision
The collision architecture has been rolled back to the accurate geometry derived directly from the interior surfaces, with planar face optimization to maximize runtime physics efficiency:

| Collision Object | Target Geometry | Vertices | Polygons | Collision Type |
| :--- | :--- | :---: | :---: | :--- |
| **`Col-Room`** | Walls, floor, ceiling, window recess | 81 | 15 | Player/Bot/Vehicle |
| **`Col-Bed`** | Frame, posts, mattress, pillow | 159 | 65 | Player/Bot/Vehicle |
| **`Col-Desk`** | Desktop, leg cutouts, computer table | 109 | 33 | Player/Bot/Vehicle |
| **`Col-Dresser`** | Dresser body, drawers, top surface | 180 | 51 | Player/Bot/Vehicle |
| **`LOSCol-*`** | Identical raycast matching meshes | 529 | 164 | Projectiles & Raycasts |

### Understanding the Engine Collision Warning
Blockland's engine outputs:
```
bedroomVanilla.dts has > 256 collision vert/faces/edges, consider simplifying that crap
```
* **Context**: This message is an engine performance *advisory* rather than a fatal rejection.
* **Precedent**: Major static maps throughout Blockland history (including `StaticMap_Original_Bedroom` and `StaticMap_SMFB`) trigger this message without experiencing collision degradation or instability.
* **Optimization Balance**: Each individual piece (`Col-Room`, `Col-Bed`, `Col-Desk`, `Col-Dresser`) is kept compact with planar coplanar dissolution (`bmesh.ops.dissolve_limit`) and loose vertex pruning, achieving the ideal balance of physical accuracy and physics performance.

---

## 4. Camera Raycast Behavior in Modern Blockland

* In Alpha Blockland, the 3rd-person camera raycast checked `InteriorObjectType` (all `.dif` interiors).
* In modern Blockland (v21+), Badspot hardcoded the camera raycast mask in C++:
  $$\text{Camera Mask} = \text{FxDTSBrickObjectType} \mid \text{InteriorObjectType} \mid \text{TerrainObjectType}$$
* `StaticObjectType` and `StaticShapeObjectType` are intentionally omitted from this mask so that dropped items, vehicles, and scenery props do not violently snap the camera into the player's head.
* Consequently, 3D static shape map environments do not block the 3rd-person camera (only brick builds do). This is consistent across all static maps in Blockland.

---

## 5. File Inventory & Specifications

```
Add-Ons/StaticMap_Bedroom_Vanilla/
├── bedroomVanilla.blend        # Master Blender 4.2 project (detail32 + Collision-1 + LOSCol-1)
├── bedroomVanilla.blend1       # Blend backup with contoured geometry
├── bedroomVanilla.dif          # Original Dec 22, 2004 Darkstar Interior
├── bedroomVanilla.dts          # Modern exported DTS 3D shape (254,213 bytes)
├── bedroomVanilla.jpg          # Map preview thumbnail
├── bedroomVanilla.mis          # Mission file for legacy pre-v21 engines
├── description.txt             # Metadata and author attribution
├── DESIGN.md                   # This architectural document
├── map.cs                      # System_StaticMaps map definition
├── namecheck.txt               # Add-on identifier ("StaticMap_Bedroom_Vanilla")
├── pref.txt                    # Spawn position and clock preferences
├── server.cs                   # Datablocks and dual-mode lifecycle loader
└── *.jpg / *.png               # 7 map textures (bluecarpet, Fabri14, gold, etc.)
```
