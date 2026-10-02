# Mohan GTA-Style Prototype

Unity 6.3 LTS (6000.3.25f1), URP.

This repository is the foundation for an original, lightweight open-world third-person prototype inspired by the genre of open-world action games.

## Current prototype foundation
- Third-person player
- WASD movement
- Sprint and jump
- Follow camera
- Procedural city-block environment
- Simple arcade cars
- Roaming NPCs
- Primitive placeholder art designed for the Iris Xe laptop target
- URP-oriented lightweight setup

## Build the first scene
1. Open the project in Unity 6.3 LTS.
2. Let Unity finish importing.
3. Use the Unity menu: Mohan Game > Build GTA-Style Prototype.
4. Unity creates Assets/_Game/Scenes/GTAPrototype.unity.
5. Open that scene and press Play.

## Controls
- WASD: move / drive
- Shift: sprint
- Space: jump
- Mouse: camera

This is an original prototype and does not copy GTA assets, characters, maps, missions, branding, or other protected game content.

## One-click Windows build

If the project is located at:

- Unity Editor: `D:\Unity Engine\Editors\6000.3.25f1\Editor\Unity.exe`
- Project: `D:\Unity Engine\Projects\MohanBattleRoyale`

close the Unity Editor, then double-click:

`BuildMohanGame.bat`

The script runs the Editor in batch mode and calls `Mohan Game > Build GTA-Style Prototype` automatically. It creates:

`Assets/_Game/Scenes/GTAPrototype.unity`

Then open the project in Unity and open that scene.

If your paths are different, edit the two variables at the top of `BuildMohanGame.bat`.

## Important

GitHub can store and update the complete Unity project, scripts, packages and editor builder, but it cannot itself launch/control the Unity Editor running on your Windows PC. The one-click batch builder is the safe bridge: GitHub provides the project, and your local Unity installation generates the scene.
