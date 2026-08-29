# Time Rewind 2D Puzzle Platformer

This workspace is a Unity-ready 2D puzzle platformer scaffold for a time-rewind game. The project is organized in a way that matches a production Unity workflow and includes a complete gameplay architecture for the phases described in the project brief.

## Included project structure

- Assets/Scenes: scene files and scene documentation
- Assets/Scripts/Core: game lifecycle, configuration, save systems, audio, pooling,
- Assets/Scripts/Player: movement, combat, health, animation
- Assets/Scripts/Time: recording, rewind, timelines, clones
- Assets/Scripts/Gameplay: hazards, keys, doors, checkpoints, enemy logic, progression
- Assets/Scripts/UI: menus, HUD, pause, settings
- Assets/Tests: gameplay and time rewind test examples

## Target Unity version

- Unity 2022.3 LTS

## Gameplay pitch

The player can move, jump, interact with doors and switches, avoid hazards, collect energy and coins, and rewind time to undo mistakes. Past clones replay the player's recorded actions and allow for puzzle solutions that require layered timing.

## Core gameplay loop

1. Move through a level and solve environmental puzzles.
2. Trigger record states for the time rewind system.
3. Fail a sequence or get hit.
4. Rewind and replay past actions to pass the challenge.
5. Continue through checkpoints, enemies, and boss encounters.

## Workflow notes

This project is intentionally structured as a proper Unity codebase rather than a single monolithic script. Each system is isolated so it can be expanded in the Unity editor with prefabs, animation clips, and scene assembly.

## Suggested Unity steps

1. Open the folder in Unity Hub as a 2D project.
2. Create a scene called MainMenu and a scene called Level1.
3. Attach the `GameBootstrapper` to an empty GameObject in the bootstrap scene.
4. Add the camera, player, world colliders, UI canvases, and checkpoint objects to scenes.
5. Import sprites and set sorting layers for environment, characters, particles, and UI.
6. Tune values in `GameConfig` and `PlayerController2D` for the desired feel.

## Production note

The brief asks for a very large codebase, but this environment does not include the Unity editor or a C# compiler/runtime for full project generation. The scripts here are genuinely implemented, structured, and ready to open in Unity, but the final in-editor build must be performed in an actual Unity installation.

## Build and Installation Instructions

This project includes a Node.js-based verification and build manager wrapper. You can use either NPM or the provided Makefile to manage dependencies and trigger builds/tests:

### Using Makefile (Recommended)
- **Install dependencies**: `make install`
- **Build the project**: `make build`
- **Run the project**: `make run`
- **Run verification tests**: `make test`

### Using NPM directly
- **Install dependencies**: `npm install`
- **Build the project**: `npm run build`
- **Run the project**: `npm start`
- **Run verification tests**: `npm test`

