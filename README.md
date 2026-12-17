# Unity 2D/3D Resource Spawning & Harvesting System

A modular, easy-to-use resource spawning, harvesting, and respawn system for **Unity (C#)** supporting both **2D** and **3D** environments. Includes a custom Inspector editor for quick level setup without writing extra code.

---

## 📦 Core Components

* **RandomSpawnZone (2D / 3D):** Handles procedural spawning of resources or any other prefabs inside a defined zone.
* **ResourceNode:** Manages resource health, taking damage/hits, and dropping loot upon depletion.
* **RestartResources:** Automatically respawns depleted resources after a configured cooldown.
* **HarvestableData (ScriptableObject):** Stores resource configuration (health, respawn time, drop settings, etc.).

---

## ✨ Features

### 2D Spawning System
* **3 Spawn Modes:**
  * `Fill Zone` — fills the available area based on spacing rules.
  * `Fixed` — spawns an exact, fixed number of objects.
  * `Random Range` — spawns a random number of objects within a min/max range.
* **Collider-Based Zones:** Works reliably with `BoxCollider2D`, `CapsuleCollider2D`, and `PolygonCollider2D`.
* **Overlap & Layer Avoidance:** Configurable minimum distance between spawned objects and an obstacle check radius to prevent spawning on unwanted layers (even inside the spawn collider).

#### 2D Requirements:
* Attach a 2D Collider to the spawn zone object, enable **`Is Trigger`**, and assign it to the **`Zone Collider`** field in the Inspector.

---

### 3D Spawning System
Includes all 2D spawning features plus 3D surface placement parameters:
* **`Extra Ray Length`:** Casts a ray downward to detect the exact ground height (up to the bottom of the collider). Increase this value if extra ray distance is needed.
* **`Ground Layer`:** Specifies which layer the raycast should hit to place the object on.
* **`Spawn Sink Depth`:** Controls how deep the spawned object sinks into the hit surface (useful for grounding rocks, trees, or ore veins on uneven terrain).

#### 3D Requirements:
* Attach a 3D Collider to the spawn zone object (`Is Trigger` enabled) and assign it to **`Zone Collider`**.
* Spawned prefabs must have a **`Mesh`** component.

---

## ⛏️ Harvesting & Respawn Setup (`ResourceNode` & `RestartResources`)

1. **Tag Setup:** Assign the **`Resources`** tag to your resource prefab so player tools/weapons can detect valid targets on hit.
2. **ScriptableObject Assignment:** Create a **`HarvestableData`** asset and assign it to the **`ResourceNode`** component in the Inspector (required for both harvesting logic and `RestartResources` to read resource settings).
3. **Inventory Integration:** The demo uses a placeholder item structure — replace the loot pickup method with your own inventory logic.

---

## 🚀 How to Install & Run Demo

1. Download the required folder (**`2D`** or **`3D`**) from this repository.
2. Copy `Assets`, `Packages`, and `ProjectSettings` into your Unity project folder (or open the downloaded folder directly via **Unity Hub**).
3. **Tested Unity Version:** `6000.2.9f1` *(may work on other versions, but not officially tested)*.

---

## 📄 License
Free to use and modify for personal and commercial Unity projects.