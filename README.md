# ObstacleCourse-unity

![Unity](https://img.shields.io/badge/Unity-2022.3.29f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-Gameplay-blue?logo=csharp)
![Status](https://img.shields.io/badge/Status-Prototype-informational)

A Unity obstacle course prototype built in C#, focused on movement, collision handling, and simple interactive hazards.  
The project explores core gameplay scripting concepts such as player control, obstacle behaviour, physics interaction, and basic scoring.

## Overview

This project is a small 3D obstacle course game where the player navigates through hazards while avoiding collisions.  
It was built as a practical Unity project to strengthen understanding of:

- Player movement with keyboard input
- Collision detection and response
- Reusable obstacle behaviours
- Rigidbody-based physics interactions
- Simple scoring and gameplay feedback

## Features

- Keyboard-based player movement using Unity input axes
- Rotating obstacles that continuously spin
- Falling obstacles that activate after a delay
- Collision feedback that changes obstacle colour after impact
- Collision counter that tracks how many unique objects the player has hit
- Lightweight and modular script setup for learning and iteration

## Gameplay

The objective is to move through the obstacle course without hitting hazards.

Current mechanics include:

- Moving the player with **WASD** or **Arrow Keys**
- Avoiding spinning and falling obstacles
- Receiving visual feedback when colliding with an object
- Tracking the number of collisions during the run

## Controls

| Input | Action |
|------|--------|
| W / A / S / D | Move player |
| Arrow Keys | Move player |

## Scripts

### `mover.cs`
Handles player movement and prints startup instructions to the Unity Console.

### `spinner.cs`
Rotates objects every frame using configurable X, Y, and Z rotation values.

### `dropper.cs`
Disables gravity at the start, waits for a short delay, then enables gravity so the object drops into the course.

### `objecthit.cs`
Detects collisions with the player, changes the object’s material colour to red, and marks it as already hit.

### `scorer.cs`
Counts how many objects the player has collided with, ignoring repeat hits on objects that were already marked.

## Project Structure

```text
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
