# BPJ

## Unity setup

The Unity-ready scripts are under `Assets/Scripts/`. Open the repository as a Unity project, or copy the `Assets` folder into an existing Unity project.

Required packages:

- Netcode for GameObjects
- Unity UI (UGUI)
- TextMeshPro
- AI Navigation (for `NavMeshAgent`)

Recommended Unity version: 2022.2 or newer, because the scripts use `FindFirstObjectByType`.

### Scene checklist

1. Add a `NetworkManager` with a transport and register every network prefab.
2. Add `NetworkObject` to player and monster prefabs. Player combat also needs a `Rigidbody`; companions need a baked NavMesh and `NavMeshAgent`.
3. Assign `_3DWeaponSystem` on each player, `PlayerStats` on the save manager, and the optional UI sliders in the Inspector.
4. Create the `Monster` and `Boss` tags before assigning them to colliders.
5. If using the legacy input path, ensure the `Fire1` input exists. Otherwise adapt the combat input to the project's Input System.

## Opening from Git

This repository is the Unity project root. Clone it, then in Unity Hub choose **Add > Add project from disk** and select the repository folder itself, not `Assets`.

The repository now includes:

- `Assets/`: scripts and future scenes/prefabs.
- `Packages/manifest.json`: pinned package dependencies.
- `ProjectSettings/ProjectVersion.txt`: Unity editor version (`2022.3.62f1`).
- `ProjectSettings/ProjectSettings.asset`: initial player settings.

On the first open, Unity resolves packages and generates `Packages/packages-lock.json` and `Library/`. `Library/` is machine-generated and excluded by `.gitignore`; do not commit it. If Unity Hub cannot find the exact editor version, install a 2022.3 LTS editor and let Unity upgrade the project settings.