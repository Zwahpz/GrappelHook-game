# GrappleHook – Mini-project

![GrappleHook poster](Images/poster.png)

## Overview of the Game

GrappleHook is a first-person movement game inspired by the ODM gear from *Attack on Titan*. The player swings between tall pillars using two "grappling hooks", one in each hand, and has to collect all the coins spread around the level as fast as possible. The genre is a physics-based movement / time-trial game.

The main parts of the game are:

- **Player** – a physics-based character (Rigidbody) moved with WASD and Space to jump. Keeps its momentum in the air, so speed built up from swinging is not lost.
- **Camera** – first-person view controlled with the mouse. Only the camera rotates, not the player body, to avoid jitter.
- **Grappling hooks** – one hook per hand (left and right mouse button). Each hook shoots a raycast from the centre of the screen and attaches a SpringJoint to the hit point. Holding the button drags the player towards the point and reels the rope in.
- **Crosshair** – turns green when something is within grappling range.
- **Coins** – spinning collectibles placed around the level. Flying through one collects it.
- **Level** – an open area with tall and tilted pillars to grapple onto.
- **Game loop** – a timer runs until all coins are collected. Then a finish screen shows the time and the best time.

Game features:

- Two independent hooks that can be used at the same time
- Swinging and "gas" pull towards the hook point while holding the button
- Air control that never slows the player down, so momentum is kept
- Timer, coin counter and a saved best time (PlayerPrefs)
- Restart at any time with R

## Controls

| Input | Action |
|---|---|
| Mouse | Look around |
| W A S D | Move |
| Space | Jump |
| Left mouse (hold) | Left hook |
| Right mouse (hold) | Right hook |
| R | Restart |
| Esc | Free the mouse cursor |

## Running It

**Play the build:**
1. Download the zip from [Releases](https://github.com/Zwahpz/GrappelHook-game/releases)
2. Unzip it and run `GrappelHook-game.exe`
3. The game requires a Windows computer with a mouse and keyboard

**Open the project:**
1. Download Unity 6.3 LTS (6000.3.7f1) or newer
2. Clone or download the project
3. Open `Assets/Scenes/SampleScene`

## Project Parts

### Scripts

- **PlayerLook** – rotates the camera with the mouse and locks/unlocks the cursor
- **PlayerMovement** – WASD movement, jumping and ground check using Rigidbody physics; uses separate ground and air control so swinging momentum is kept
- **GrappleHook** – raycast to find the hook point, creates/removes a SpringJoint, draws the rope with a LineRenderer, and pulls the player towards the hook while the button is held
- **Crosshair** – changes colour when a grappleable object is in range, reading range and layer from GrappleHook
- **Collectible** – makes a coin spin and reports to the GameManager when the player flies through it
- **GameManager** – counts coins, runs the timer, shows the finish screen, saves the best time and handles restart

### Models & Prefabs

- All models (player, pillars, coins) are made with Unity primitives
- Coin prefab with a trigger collider
- NoFriction physics material so the player does not stick to walls
- Input handled with Unity's Input System (InputActions set in the Inspector)

## Timetable

| Task | Time it took (in hours) |
|---|---|
| Planning the game idea and scope | 0.5 |
| Setting up Unity project and test level (ground, pillars, layers) | 0.5 |
| Player setup (Rigidbody, camera, hands, physics material) | 0.5 |
| Camera look and movement script (WASD, jump, ground check) | 1.0 |
| Grappling hook (raycast, SpringJoint, rope, pull and reel-in) | 2.5 |
| Input setup with the Input System | 0.75 |
| Crosshair and fix for grappling from the ground | 1 |
| Coins, timer, best time and restart (GameManager) | 1.5 |
| UI layout and testing | 1. |
| Level adjustments and playtesting | 0.5 |
| Build, backup and GitHub upload, Video recording, making readme | 1.5 |
| **All** | **11.25** |

