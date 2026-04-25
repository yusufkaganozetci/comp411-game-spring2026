# comp411-game-spring2026

A game that is created throughout the COMP-411 course. This 2D project is developed week-by-week for educational purposes, serving as a practical demonstration of core game development concepts in Unity. It is designed to help students learn by building a playable game from scratch.

## 📚 Topics Covered
Throughout the development of this project, we have explored a wide range of essential Unity concepts:
* **World Building:** Tilemaps and Parallax Backgrounds for creating depth in a 2D space.
* **Core Systems:** Prefabs, Scene Management, and UI Management for menus and settings.
* **Physics & Collision:** Rigidbody2D, Colliders, and environmental hazard triggers like spikes and fire.
* **Player Mechanics:** Input Handling, physics-based smooth movement, and jumping.
* **Combat Systems:** Raycasting with `LineRenderer` visuals for precise shooting mechanics.
* **Artificial Intelligence:** A* Pathfinding combined with custom Raycast gap/wall detection, allowing enemies to navigate complex terrain and jump over obstacles.
* **Visuals & Feedback:** 2D Animation state machines, `SmoothDamp` Camera Follow systems, and instantiated Particle Systems for landing dust and death effects.
* **Audio Systems:** Managing background music and one-shot Sound Effects (SFX) using a persistent Singleton pattern, along with an Audio Mixer setup for granular volume control.

## 🎮 Controls & Mechanics
* **Movement:** Use Horizontal inputs (`A`/`D` or `Left`/`Right` Arrows) to move. The character automatically flips its sprite based on direction.
* **Jump:** Press `Space` to jump. Uses a ground sensor to prevent double jumping.
* **Combat Stance:** Press `F` to toggle the combat idle animation state.
* **Laser Attack:** Press `Q` to shoot a laser from the character's eyes. This uses a Raycast and instantly kills any enemy it hits.
* **Melee Attack:** `Left-Click` to perform a sword swing animation. *(Note: Damage application for this attack is currently under development)*.

## ⚙️ Architecture & Core Scripts
This project is modularized using several manager scripts to keep the code clean and understandable:
* `PlayerManager.cs`: Handles player inputs, physics-based movement, ground detection (`Sensor_Bandit`), animations, and death/respawn coroutines.
* `EnemyAI.cs`: Utilizes the A* Pathfinding Project to track the player, calculates jumps over gaps or walls using Raycasts, and handles enemy states and particle effects.
* `EnemySpawnManager.cs`: A singleton that manages the automatic spawning and delayed respawning of enemies at designated randomized locations.
* `RaycastManager.cs`: Controls the logic and `LineRenderer` visual representation of the player's laser attack.
* `AudioManager.cs` & `SoundMixerManager.cs`: Work together to play looping music and SFX while allowing UI sliders to adjust Master, Music, and SFX volumes via an AudioMixer.
* `SceneLoader.cs` & `UIManager.cs`: Handle the flow between different scenes and the toggling of UI panels like the Settings Menu.
* `CameraFollow.cs`: Ensures the camera smoothly tracks the player with customizable offsets and damping.

## 🚀 Future Implementations / To-Do
* Add hitboxes and health tracking logic to the melee (sword) attack.
* Expand enemy types and behaviors (e.g., ranged enemies).
* Add scoring, level progression, or collectable items.
