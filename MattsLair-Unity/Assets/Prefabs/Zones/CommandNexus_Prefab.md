# Command Nexus Prefab Configuration

## Overview
The Command Nexus is the central hub of Matt's Lair, containing all primary interaction stations, design tools, and teleportation portals to other zones.

## Components

### GameObject Hierarchy
```
CommandNexus (Root)
├── NexusFloor (200x200m platform)
│   ├── FloorMesh (Gunmetal material)
│   ├── GridLines (Teal accent)
│   └── Collider
├── CentralPillar
│   ├── PillarMesh (Angular geometry)
│   └── HolographicCore (Rotating)
├── Stations/
│   ├── DesignCanvas (Station 1)
│   ├── SystemsForge (Station 2)
│   ├── LinuxRig (Station 3)
│   ├── SubstackReader (Station 4)
│   ├── ManifestoProjector (Station 5)
│   └── ProblemSolviumStation (Station 6)
├── Teleporters/
│   ├── ToAbyssGalleries (Portal)
│   ├── ToProliferationArena (Portal)
│   ├── ToPrivateSanctum (Portal - Owner only)
│   └── ToOrbitalHaven (Portal)
└── Lighting/
    ├── CeilingLights (Point lights array)
    └── AccentGlow (Teal strips)
```

## Station Descriptions

### 1. Design Canvas
- **Type**: Interactive holographic editor
- **Features**: 
  - Infinite 3D workspace
  - Blender-like controls
  - Export to Udon blueprints
  - AI auto-rig assistance
- **Script**: CanvasEditor.cs
- **UI**: WorldModel interface

### 2. Systems Forge
- **Type**: Framework builder
- **Features**:
  - Drag-drop magical-rational frameworks
  - Simulate immortality designs
  - TARDIS scale adjustments
- **Script**: SystemsForge.cs

### 3. Linux Rig
- **Type**: Virtual terminal
- **Features**:
  - Code execution simulation
  - Performance benchmarking
  - Displays system specs
- **Script**: VirtualTerminal.cs

### 4. Substack Reader
- **Type**: Content archive
- **Features**:
  - Holographic post display
  - Voice narration
  - "Proliferate" share button
- **Script**: SubstackDisplay.cs

### 5. Manifesto Projector
- **Type**: Essay presentation system
- **Features**:
  - Full text projection
  - Video player integration
  - Endorsement system
- **Script**: ManifestoProjector.cs

### 6. ProblemSolvium Station
- **Type**: Puzzle/challenge system
- **Features**:
  - Logic gate puzzles
  - Design challenges
  - Leaderboard integration
- **Script**: HighScoreBoard.cs

## Teleporter Portals
- **Visual**: Red/Teal shader effects
- **Type**: VRC_Portal
- **Script**: ZoneTeleporter.cs
- **Cooldown**: 0.5s between uses
- **Effects**: Particle bursts on use

## Materials
- Gunmetal: #263238, Rough
- FireChromeRed: Portal frames
- PlasmaTeal: Accent lighting
- Holographic: Custom shader with transparency

## Performance Specs
- **Tris**: ~150,000 (with LOD)
- **Materials**: 8 shared
- **Draw Calls**: 15
- **Scripts**: 10 active
- **Particles**: 2000 total

## Integration Notes
1. Position at (0, 0, 100) - 100m from Entry Throne
2. Assign all station scripts in inspector
3. Link teleporter destinations
4. Configure leaderboard API endpoints
5. Test all interactive elements
6. Bake occlusion culling data
