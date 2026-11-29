# Ophelia's Way Home 3D

**An unfinished first-person psychological horror game developed in Unity and C#.**

> Project status: Development discontinued — source code preserved for other developers.

## About the project

Ophelia's Way Home was a game I worked on, exploring horror, stealth, environmental puzzles, and narrative-driven gameplay.

Unfortunately, I stopped working on the game partway through development. It never reached completion, and I never made any money from it. However, a considerable amount of work went into its gameplay mechanics and underlying systems, and I didn't want all of that work to go to waste.

Rather than leaving the project forgotten on my computer, I'm sharing its source code so other game developers can learn from it, explore how the systems were built, and eventually adapt them for their own projects under the project's open-source license once added.

The game may never be finished, but hopefully some of its code will find a home in another project.

## Gameplay systems

The repository contains implementations and prototypes of the following systems. Some are incomplete or may require additional work before being reused.

| System | Description |
| --- | --- |
| [First-person player controller](Assets/Scripts/PlayerScripts) | Walking, running, jumping, crouching, camera look, stamina and player sound. |
| [Enemy AI](Assets/Scripts/EnemyScripts) | NavMesh navigation, a finite state machine with patrol, idle, investigation and chase states, and a suspicion system influenced by visibility, player sound and flashlight usage. Investigation is unfinished. |
| [Inventory and items](Assets/Scripts/InventoryScripts) | ScriptableObject-based item definitions, item collection, in-hand items, consumables and item-specific behaviours. |
| [Flashlight](Assets/Scripts/InventoryScripts/ItemsBehaviorScripts/FlashlightScripts) | Battery drain, light intensity, charge UI and an upgrade that allows charging near light sources. |
| [Environmental interactions](Assets/Scripts/IntractableObjectsScripts) | Interactable objects, interaction prompts, hiding spots and lock-related interactions. |
| [Puzzles](Assets/Scripts/Puzzles) | Item-based and environmental puzzle prototypes, including locks, upgrade tables and fire-related puzzles. |
| [Drawing book](Assets/Scripts/DrawingBookScripts) | Collectible pages, page examination, inspection animations and drawing book interactions. |
| [Dialogue](Assets/Scripts/DialogsScripts) | ScriptableObject-based dialogue sequences, dialogue display and custom editor tools. |
| [Cutscenes](Assets/Scripts/CutscenesController) | Timeline-based cinematic sequences and camera markers. |
| [Camera effects](Assets/Scripts/CameraScripts) | First-person camera, camera shake, jumpscare effects and item inspection cameras. |
| [Lockers and breakable objects](Assets/Scripts/LockerScripts) | Locker interactions, breakable boxes and glass-related behaviours. |
| [UI](Assets/Scripts/UIScripts) | Inventory, stamina, flashlight, drawing book and item guides. |
| [Scene transitions](Assets/Scripts/PortalScripts) | Basic portal-triggered scene loading. |

## Technologies

- Unity 6 (suggested by the package versions; exact editor version is not tracked)
- C#
- Universal Render Pipeline (URP)
- Cinemachine
- Unity AI Navigation / NavMesh
- Unity Timeline
- Unity Input System
- TextMesh Pro
- Unity URP Volumetric Light

## Project structure

```text
Assets/
├── Scripts/          # Gameplay systems and C# scripts
├── Scenes/           # Game levels and test scenes
├── Prefabs/          # Reusable game objects and UI elements
├── Animation/        # Animation clips, controllers and timelines
├── Materials/        # Materials and skyboxes
└── Settings/         # Rendering and project assets
Packages/             # Unity package dependencies
ProjectSettings/      # Unity project configuration
```

Most of the reusable code can be found in [`Assets/Scripts/`](Assets/Scripts).

## Getting started

1. Clone the repository:

   ```bash
   git clone https://github.com/Erfankhodami/OpheliasWayHome3D.git
   ```

2. Add the cloned folder as a project in Unity Hub.
3. Open it using a compatible Unity 6 editor and let the Package Manager restore dependencies.
4. Explore `Assets/Scripts/` and `Assets/Scenes/`. `BusStop.unity` and `Into the woods.unity` are the two scenes configured in the build settings.

**Important:** This repository excludes `Assets/ExternalAssets/` and `ProjectSettings/ProjectVersion.txt`. Some models, textures or other dependencies may be missing, and you may need to restore references or configure prefabs and components manually. The project is not guaranteed to build or run as-is.

## Using the code

The intention is to make the original gameplay code available for learning, experimentation and reuse in other games. Some systems depend on each other or on specific Unity scene configurations, so they may need to be adapted rather than copied directly.

Development has stopped, and there is no guarantee of future updates, bug fixes or support.

## License

The intention is to release the original source code under an open-source license. Until a `LICENSE` file is added, no blanket permission to copy, modify or redistribute the code is granted.

Third-party packages, fonts, artwork and other assets are subject to their own respective licenses and are not automatically covered by the project's future code license.

---

Thanks for checking out the project. If something here helps you build your own game, then the time I spent working on it was worth it.
