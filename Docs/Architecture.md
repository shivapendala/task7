# Project Architecture

## Folder Layout

- Assets/Scripts/Core: bootstrap, managers, config, save, level flow
- Assets/Scripts/Player: player movement, animation, health, respawn
- Assets/Scripts/Time: recording, rewind, clone replay systems
- Assets/Scripts/Gameplay: doors, keys, hazards, enemies, pickup objects
- Assets/Scripts/UI: menu and HUD scripts
- Assets/Tests: NUnit unit tests and gameplay validation

## Runtime Systems

- GameBootstrapper handles startup and singleton setup.
- GameManager manages scene flow, state, score, and progression.
- SaveSystem stores progress to Application.persistentDataPath.
- TimeRecorder stores movement and action snapshots.
- PastPlayerClone replays recorded state for ghost/clone sequencing.
- LevelManager coordinates mission progression.
- AudioManager owns global music and SFX playback.

## Recommended Unity Setup

1. Create empty GameObjects for Player, LevelRoot, UI, Audio, and Managers.
2. Attach components from the script set to these objects.
3. Add BoxCollider2D and Rigidbody2D to the player and relevant environment objects.
4. Build a Tilemap floor and walls using a 2D physics layer.
5. Create key, coin, and energy pickup prefabs with triggers.
6. Arrange checkpoints, doors, and switch logic in each scene.
