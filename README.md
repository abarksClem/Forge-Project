# Forge Project

This is a 2D metroidvania project being developed in Unity. The project is still a work in progress, with player, enemy, combat, and level systems being built out.

## Built With

- Unity 6
- Universal Render Pipeline (2D)
- C#
- Unity Input System

## Getting Started

1. Clone or download this repository.
2. Open Unity Hub and choose **Add project from disk**.
3. Select the `Forge-Project-main` folder (the folder containing `Assets`, `Packages`, and `ProjectSettings`).
4. Open the project using Unity `6000.6.6f1`.
5. Open a scene from `Assets/_Project/Scenes/` to explore the project.

The main project scenes currently include:

- `Regions/Level1_AshenNave`
- `Regions/Tutorial_TrialOfAsh`
- `Test/BaseScene`
- `Test/CombatDemo`

There is also a default `Assets/Scenes/SampleScene.unity` scene.

## Controls

The project uses Unity's Input System. The current keyboard bindings include:

| Action | Keyboard |

| Move | W, A, S, D or arrow keys |

| Jump | Space |

| Attack | J |

| Parry | K |

| Interact | E |

| Sprint | Left Shift |

| Crouch | C |

| Previous / Next | 1 / 2 |

Some actions also have gamepad bindings set up. Controls may change as development continues.

## Project Structure

- `Assets/_Project/Scripts/` – game scripts, organized into Core, Enemies, Player, UI, Utilities, and World.
- `Assets/_Project/Scenes/` – level and test scenes.
- `Assets/_Project/Art/` – project art and placeholder sprites.
- `Assets/ThirdParty/` – imported third-party assets.
- `Assets/Settings/` – Unity and input settings.
- `Docs/` – project diagrams and design documentation.
- `DevLogs/` – development notes and progress updates.

## Current State

This is an active project and not a finished game. Some systems and scenes are still being developed, so features and controls may be incomplete or change over time. Check the `DevLogs` folder for development updates and the `Docs` folder for project diagrams.
