# 2D Flappy Bird Clone (Unity)

A playable 2D arcade clone of Flappy Bird built from scratch in **Unity 6** using C#.

## Gameplay Preview


https://github.com/user-attachments/assets/3dc0a0af-8306-4fa7-80d5-98c74e4274bf




## Features & Mechanics
* **Physics-Based Movement:** Responsive vertical impulse jumping using `Rigidbody2D` velocity control.
* **Infinite Obstacle Spawning:** Procedural pipe pair generation with randomized vertical gap heights and automatic off-screen cleanup.
* **Score & Game State System:** Real-time score tracking and Game Over / Restart loop managed via a central `GameManager`.
* **2D Collision Detection:** Trigger-based score zones and solid `BoxCollider2D` obstacle boundaries.

## Controls
* **Spacebar / Left Mouse Click:** Flap upward

## Tech Stack
* **Engine:** Unity 6 (2D Core)
* **Language:** C#

## How to Run Locally
1. Clone the repository:
   ```bash
   git clone [https://github.com/sahasranalla16-art/unity-flappy-bird.git](https://github.com/sahasranalla16-art/unity-flappy-bird.git)
   ```
2. Open **Unity Hub**, click **Add > Add project from disk**, and select the cloned folder.
3. Open the main scene inside `Assets/Scenes/` and press **Play**.


