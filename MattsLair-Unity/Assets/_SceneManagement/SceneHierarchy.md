# Matt's Lair Scene Hierarchy

## VRChat World Scene Structure

```
MattsLair (VRCWorld)
├── Environment/
│   ├── VoidAbyss (ProceduralMesh + Udon: Infinite fall/teleport)
│   ├── LogoMonument (50m extruded "MATT'S LAIR" - MeshCollider climbable)
│   └── NeonSigils (ParticleSystem + Udon: Buff holograms)
│
├── Zones/
│   ├── EntryThrone (Prefab) - Spawn point with bio hologram
│   ├── CommandNexus (Prefab) - Central hub with stations
│   ├── AbyssGalleries (Prefab x4, rotating) - Portfolio displays
│   ├── ProliferationArena (Prefab) - Social coliseum
│   ├── PrivateSanctum (TrustRank=Owner only) - TARDIS office
│   └── OrbitalHaven (Prefab) - Zero-G ring from metaverse fork
│
├── Lighting/
│   ├── GlobalVolumetric (HDRP Sky)
│   └── ZoneLights (Point + Spot)
│
├── Managers/
│   ├── WorldManager (UdonSharp: Private/Public toggle, Player scanner)
│   ├── AudioManager (FMOD)
│   ├── PerformanceOptimizer (LODGroup, Occlusion)
│   └── GitIntegrator (Udon: Clone/fork in-world)
│
└── SpawnPoints/ - VRC_PlayerSpawn (logo base)
```

## World Configuration
- **Scale**: 500m x 500m (feels infinite via voids)
- **Spawn**: Logo base with TARDIS expansion effect
- **Capacity**: 40 players
- **Performance Target**: 72 FPS Quest 2/3, Extreme PC
- **Pipeline**: Performance mode first, then Medium for public
