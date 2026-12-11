# Run, Ceci, run!

**Fast little paws, big mischief!**

*Run, Ceci, run!* is a 2D side-scrolling platformer built in Unity where you play as **Ceci**, an agile, curious, and slightly mischievous cat turning the house into her personal playground. Jump across furniture and boxes, collect treats and fish for bonus points, and reach the exit door across three rooms before grumpy **José** catches up to you!

---

## 🎮 Play Online
* **Playable WebGL Build (Desktop & Mobile):** [https://nikov280.itch.io/run-ceci-run](https://nikov280.itch.io/run-ceci-run)

---

## 🕹️ Controls

### Desktop (Keyboard)
* **Move Left / Right:** `Left` / `Right` Arrow keys
* **Jump:** `Spacebar`

### Mobile (Touch)
* **Move Left / Right:** On-screen `◀` and `▶` buttons
* **Jump:** On-screen `JUMP` button

---

## 🏠 Levels & Gameplay
1. **Level 01 – Sitting Room:** Leap across cardboard boxes, scratching posts, and the sofa while dodging José.
2. **Level 02 – Kitchen:** Navigate stools, tables, and kitchen obstacles at a faster pace.
3. **Level 03 – Bedroom:** Final sprint past nightstands and bedroom furniture to escape for good.

### Scoring & Rules
* **Treats:** `+10` points each
* **Fish:** `+25` points each
* **Obstacle Bonus:** `+12` points per obstacle cleared cleanly without bumping into it
* **Lives:** You start each room with **3 lives** — if José catches you, you lose a life and get brief invulnerability to recover.

---

## 🛠️ Technical Overview
* **Engine:** Unity (C# / WebGL)
* **Architecture:** Self-contained game loop (`Assets/Scripts/Game.cs`) handling state management (`Menu`, `Help`, `Options`, `Play`, `Exit`, `Pause`, `Done`, `Over`), custom 2D physics/collision detection, sprite sheet animation, dynamic camera tracking, audio playback, and responsive virtual canvas scaling (495 × 330 logical coordinates scaled to 1440 × 960 native output) with multi-touch support.

---

## 📂 Project Structure
```text
├── Assets/
│   ├── Editor/           # Editor utilities
│   ├── Resources/        # Sprites, backgrounds, UI assets, fonts, and audio clips
│   ├── Scripts/
│   │   └── Game.cs       # Main game logic, physics, UI rendering, and touch controls
│   └── Main.unity        # Main scene
├── Packages/             # Unity package manifest
└── ProjectSettings/      # Project and build settings
