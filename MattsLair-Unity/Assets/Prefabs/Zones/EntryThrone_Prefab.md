# Entry Throne Prefab Configuration

## Overview
The Entry Throne serves as the primary spawn point and welcome area for Matt's Lair. It features the massive "MATT'S LAIR" logo monument and greeting systems.

## Components

### GameObject Hierarchy
```
EntryThrone (Root)
├── LogoMonument (50m tall extruded text)
│   ├── LogoMesh (MeshRenderer)
│   ├── LogoCollider (MeshCollider, Climbable)
│   └── LogoEmission (Emissive Material)
├── WelcomeStation
│   ├── HoloProjector (Bio display)
│   ├── VRC_Station (Sit point)
│   └── InteractionTrigger
├── SpawnPoints (VRC_PlayerSpawn array)
└── AmbientEffects
    ├── TealGlow (Particle System)
    └── RedPulse (Point Lights)
```

## Required Components

### 1. Logo Monument
- **Mesh**: Custom extruded "MATT'S LAIR" text model
- **Material**: FireChromeRed (Emissive)
- **Collider**: MeshCollider (Convex: false, Climbable: true)
- **Scale**: 50m height, proportional width
- **LOD Levels**: 4 (LOD0-3)

### 2. Welcome Station
- **VRC_Station**: Allow sitting, desktop compatible
- **Hologram Display**: Bio scan UI
- **Audio Source**: Welcome message playback
- **Udon Script**: WelcomeGreeter.cs

### 3. Spawn Points
- **Count**: 8 spawn points in arc formation
- **Spacing**: 2m between each spawn
- **Orientation**: Facing logo monument
- **Type**: VRC_PlayerSpawn

## Udon Scripts
- WorldManager.cs (reference)
- AudioManager.cs (reference)
- BiographyScanner.cs (custom)

## Materials
- FireChromeRed: #FF1744, Metallic, Emissive 2.0
- PlasmaTeal: #00E5FF, Glowing accents
- VoidBlack: #000000, Background

## Particle Effects
- **Teal Glow**: Continuous ambient, 1000 particles
- **Red Pulse**: Intermittent, synced to audio BPM
- **Welcome Burst**: Triggered on player spawn

## Performance Specs
- **Tris**: ~50,000 (with LOD)
- **Materials**: 3 shared
- **Draw Calls**: 5
- **Scripts**: 2 active

## Integration Notes
1. Place at world origin (0, 0, 0)
2. Assign WorldManager reference in inspector
3. Configure spawn point orientations
4. Bake lighting for emissive surfaces
5. Test climbable colliders
