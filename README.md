# CCT382 Unity Game

A 3D third-person gameplay prototype built in Unity featuring responsive character locomotion, directional rolling, data-driven energy spellcasting, and dynamic combat UI feedback.

---

## Core Mechanics & Previews

### 1. Run Mechanic
Smooth third-person movement with directional sprint capabilities, driven by Unity's Input System and synced with an Animator Controller.

![Run Mechanic](assets/gifs/run-mechanic.gif)
> **GIF to capture (`run-mechanic.gif`):** Record 3–5 seconds of the character transitioning from idle/walk into a sprint across the environment.

---

### 2. Roll Mechanic (`Ctrl`)
Pressing **`Ctrl`** triggers a directional dodge roll, allowing the player to quickly reposition and evade incoming hazards or enemy attacks.

![Roll Mechanic](assets/gifs/roll-mechanic.gif)
> **GIF to capture (`roll-mechanic.gif`):** Record 3–5 seconds showing the character pressing `Ctrl` to perform a roll while moving or dodging an obstacle.

---

### 3. Energy Spellcasting (`Left Click`)
Pressing **`Left Click`** launches an energy projectile toward the target direction. Casting consumes energy from the on-screen **Energy Bar** and triggers a **Cooldown** indicator before the spell can be fired again.

![Spell Cast Mechanic](assets/gifs/spell-cast.gif)
> **GIF to capture (`spell-cast.gif`):** Record 4–6 seconds showing a `Left Click` spell cast, clearly capturing the projectile firing, the energy bar depleting, and the cooldown resetting.

---

### 4. Health & Damage System
Player health is tracked dynamically and displayed via an on-screen **Health Bar** whenever damage is taken—specifically when colliding with **hazard cubes** or getting hit by the **pill enemy**.

![Health and Damage System](assets/gifs/health-and-damage.gif)
> **GIF to capture (`health-and-damage.gif`):** Record 4–6 seconds showing the player taking damage from walking into a hazard cube and/or being attacked by the pill enemy, highlighting the health bar appearing and updating.

---

## Controls

| Action | Input |
| :--- | :--- |
| **Move** | `W` `A` `S` `D` / Arrow Keys |
| **Run / Sprint** | `Shift` |
| **Roll** | `Ctrl` |
| **Cast Spell** | `Left Click` |

---

## Architecture Summary

The project is organized into modular, decoupled gameplay systems:

* **Player Locomotion & Combat (`CharacterController` / Input System):** Handles movement vectors, sprint speed multipliers, `Ctrl`-triggered dodge rolls, and animation state transitions.
* **Spellcasting & Resource System:** Manages `Left Click` projectile instantiation, energy consumption, regeneration rates, and cooldown timers using modular spell parameters (`ScriptableObjects`).
* **Health & Hazard Interaction:** Detects trigger/collision events from environmental hazard cubes and enemy pill attacks, applying damage and broadcasting health state changes.
* **Reactive HUD / UI Controller:** Listens to gameplay events to update the Energy Bar, Cooldown indicator, and contextual Health Bar in real time without tight coupling to core player logic.

---

## Project Structure

```text
CCT382-Unity-Game/
├── Assets/
│   ├── Animations/        # Animator Controllers and character movement/roll clips
│   ├── Prefabs/           # Player, energy projectiles, hazard cubes, and pill enemy
│   ├── Scenes/            # Main gameplay level and test scenes
│   ├── ScriptableObjects/ # Modular spell data (energy cost, cooldown, speed)
│   └── Scripts/           # C# scripts for locomotion, spellcasting, health, and UI
├── Packages/              # Unity package manifest and dependencies
├── ProjectSettings/       # Input System bindings, physics layers, and build settings
└── README.md
```

---

## Running the Build

### Option A: Play the Standalone Build
1. Navigate to the **[Releases](../../releases)** page (or your build directory) and download the latest build archive.
2. Extract the `.zip` file to a local folder.
3. Launch **`CCT382 Unity Game.exe`** (Windows) or **`CCT382 Unity Game.app`** (macOS).

### Option B: Open in Unity Editor
1. Clone this repository:
   ```bash
   git clone https://github.com/WassabiAlam/CCT382-Unity-Game.git
   ```
2. Open **Unity Hub**, click **Add**, and select the cloned project folder.
3. Open the project in the matching Unity Editor version.
4. In the **Project** window, navigate to `Assets/Scenes/` and open the main gameplay scene.
5. Press the **Play** button at the top of the Unity Editor.
