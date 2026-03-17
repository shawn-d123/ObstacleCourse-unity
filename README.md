<div align="center">

# 🏁 ObstacleCourse

**A Unity obstacle course prototype — movement, hazards, and physics-driven gameplay.**

![Unity](https://img.shields.io/badge/Unity-2022.3.29f1-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-Gameplay_Scripting-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![Status](https://img.shields.io/badge/Status-Prototype-2ea44f?style=for-the-badge)

Navigate spinning hazards. Dodge falling obstacles. Don't get hit.

---

</div>

## About

A small 3D obstacle course game where the player weaves through hazards while avoiding collisions. Built as a hands-on Unity project to strengthen core gameplay scripting — player control, obstacle behaviour, physics interaction, and scoring.

<br>

## Gameplay

Move through the course without hitting hazards. Each collision is tracked and triggers a visual colour change on the object you hit.

| Input | Action |
|:---|:---|
| `W` `A` `S` `D` | Move player |
| `Arrow Keys` | Move player |

**Mechanics at a glance:**
- Spinning obstacles that rotate continuously
- Falling obstacles that drop in after a timed delay
- Visual feedback on collision — objects turn red
- A running collision counter that ignores repeat hits

<br>

## Scripts

| Script | Role |
|:---|:---|
| `mover.cs` | Player movement via keyboard input, prints startup instructions to console |
| `spinner.cs` | Rotates objects each frame using configurable X, Y, Z values |
| `dropper.cs` | Disables gravity on start, waits a delay, then drops the object into the course |
| `objecthit.cs` | Detects player collisions, changes material colour to red, flags object as hit |
| `scorer.cs` | Counts unique collisions, skipping objects already flagged |

<br>

## Project Structure

```
ObstacleCourse-unity/
├── Assets/
│   ├── Scenes/
│   │   └── SampleScene.unity
│   ├── materials/
│   ├── prefabs/
│   └── scripts/
│       ├── dropper.cs
│       ├── mover.cs
│       ├── objecthit.cs
│       ├── scorer.cs
│       └── spinner.cs
├── Packages/
└── ProjectSettings/
```

<br>

## Tech Stack

| | |
|:---|:---|
| **Engine** | Unity 2022.3.29f1 |
| **Language** | C# |
| **Physics** | Unity Rigidbody system |
| **Input** | Default Unity input axes |

<br>

## How to Run

```
1. Clone this repository
2. Open the project in Unity 2022.3.29f1
3. Open SampleScene
4. Press Play in the Unity Editor
```

<br>

## What I Practised

This project was useful for building experience with:

- `MonoBehaviour` scripting and lifecycle methods
- Runtime behaviour using `Update()`
- Collision detection with `OnCollisionEnter`
- Working with `Rigidbody` and gravity toggling
- Using tags to control gameplay logic
- Keeping scripts simple, modular, and reusable

<br>

## Possible Improvements

| Area | Idea |
|:---|:---|
| Progression | Win condition and finish line |
| Challenge | Timer system |
| UI | Score display and status overlay |
| Recovery | Checkpoints and respawning |
| Design | More obstacle variety and level layout |
| Polish | Sound effects and visual feedback |

<br>

---

<div align="center">

**A compact Unity project demonstrating core scripting fundamentals through a playable obstacle course prototype.**

Built as a foundation for larger projects involving movement, hazards, and interactive level mechanics.

</div>
