# Matt's Lair - VRChat World Unity Project

![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)
![Unity 2022.3 LTS](https://img.shields.io/badge/Unity-2022.3%20LTS-blue.svg)
![VRChat SDK3](https://img.shields.io/badge/VRChat-SDK3%20Worlds-purple.svg)

> **Your ultimate personal command center in VRChat** - A high-tech, angular fortress for designing realities, interfacing with AI companions, and dominating social dynamics.

## 🎯 Project Overview

**Matt's Lair** is a VRChat world design inspired by futurist autonomy, systems design mastery, and magical-rational fusion. Built with Unity 2022.3 LTS and VRChat SDK3, this world features:

- 🏰 **Massive 50m "MATT'S LAIR" logo monument** (climbable)
- 🤖 **AI Companion Pods** for interactive bot assistants
- 🎨 **Design Canvas** - holographic 3D editor
- 📊 **Command Nexus** - central hub with multiple stations
- 🌌 **Infinite Void Spaces** with safety teleportation
- 🎵 **Dynamic Audio** synced to player count
- ⚡ **Optimized Performance** - 72 FPS on Quest, extreme quality on PC

## 📋 Table of Contents

- [Features](#features)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [World Zones](#world-zones)
- [Technical Specifications](#technical-specifications)
- [Performance](#performance)
- [Development](#development)
- [Contributing](#contributing)
- [License](#license)

## ✨ Features

### Core Systems
- **Private/Public Mode Toggle** - Owner-controlled world access
- **Dynamic LOD System** - Optimizes based on player count
- **GitHub Integration** - Display stats and bio information
- **Audio Management** - FMOD-based spatial audio with voice modulation
- **Performance Optimizer** - Automatic quality adjustment

### Interactive Stations
1. **Design Canvas** - Holographic 3D modeling interface
2. **Systems Forge** - Framework builder for magical-rational designs
3. **Linux Rig** - Virtual terminal simulation
4. **Substack Reader** - Content archive with voice narration
5. **Manifesto Projector** - Essay presentation system
6. **ProblemSolvium** - Puzzle challenges with leaderboards

### Zones
- **Entry Throne** - Spawn area with bio hologram
- **Command Nexus** - Central hub (200x200m)
- **Abyss Galleries** - Floating platforms over void
- **Proliferation Arena** - Social coliseum
- **Private Sanctum** - Owner-only TARDIS office
- **Orbital Haven** - Zero-G walkways

## 📁 Project Structure

```
MattsLair-Unity/
├── Assets/
│   ├── _SceneManagement/      # Main scene and hierarchy
│   ├── Materials/
│   │   ├── Palette/            # Core color materials
│   │   └── Shaders/            # Custom shader graphs
│   ├── Prefabs/
│   │   ├── Zones/              # Major world zones
│   │   ├── Interactables/      # Interactive elements
│   │   └── VFX/                # Particle effects
│   ├── Scripts/
│   │   ├── Udon/               # UdonSharp behaviors
│   │   └── Managers/           # Global managers
│   ├── Audio/                  # FMOD sound banks
│   ├── Models/                 # 3D meshes and assets
│   ├── Textures/               # Texture assets
│   └── UI/                     # User interface elements
├── ProjectSettings/            # Unity project settings
└── Packages/                   # VRChat SDK and dependencies
```

## 🚀 Getting Started

### Prerequisites
- **Unity Hub** 2023+ 
- **Unity 2022.3.42f1 LTS** (with Android Build Support for Quest)
- **VRChat Creator Companion** (VCC)
- **VRChat SDK3 Worlds** 3.9.0+
- **UdonSharp** 1.1.2+
- **Git** (for version control)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/MatthewPChapdelaine/matts-lair-vrchat.git
   cd matts-lair-vrchat
   ```

2. **Open in VRChat Creator Companion**
   - Launch VCC
   - Click "Add Existing Project"
   - Navigate to cloned folder
   - VCC will auto-import SDK3 and UdonSharp

3. **Open in Unity**
   - VCC → "Open Project" button
   - Unity will import all assets (may take 5-10 minutes)

4. **Verify SDK Installation**
   - Top menu: VRChat SDK → Show Control Panel
   - Sign in with VRChat account
   - Verify SDK version 3.9.0+

### Quick Start Scene

1. Open `Assets/_SceneManagement/MattsLair.unity`
2. Hierarchy should show:
   - VRCWorld (root)
   - Environment/
   - Zones/
   - Managers/
   - Lighting/

3. **Test in Editor**
   - Press Play in Unity
   - VRChat SDK will simulate local player
   - Test interactions

4. **Build for VRChat**
   - VRChat SDK → Show Control Panel
   - Build & Publish tab
   - "Build & Test" for offline testing
   - "Build & Publish" to upload

## 🌍 World Zones

### Entry Throne
- **Size**: 100x100m
- **Features**: 50m logo monument, spawn points, bio hologram
- **Scripts**: WorldManager, AudioManager

### Command Nexus  
- **Size**: 200x200m
- **Features**: 6 interactive stations, teleporter hub
- **Scripts**: CanvasEditor, SystemsForge, HighScoreBoard

### Abyss Galleries
- **Type**: Procedural floating platforms
- **Features**: Rotating displays, portfolio showcases
- **Safety**: InfiniteVoid script active

### Proliferation Arena
- **Size**: 150x150m
- **Features**: Debate pits, high-score boards
- **Capacity**: 40 players optimized

### Private Sanctum
- **Access**: Owner only (trust rank)
- **Size**: 100x100m
- **Features**: TARDIS office, Linux rig sim

### Orbital Haven
- **Type**: Zero-G ring
- **Diameter**: 300m circular
- **Features**: Starfield dome, metaverse integration

## 🔧 Technical Specifications

### Performance Targets
| Metric | Target | Implementation |
|--------|--------|----------------|
| Triangle Count | <2M | LOD system, occlusion culling |
| Draw Calls | <500 PC / <200 Quest | GPU instancing |
| Materials | <100 | Texture atlasing, shared materials |
| Active Scripts | <50 | Lazy loading, pooling |
| Particles | <10k | GPU particles, bounds culling |
| Frame Rate | 72+ FPS Quest / 90+ FPS PC | Dynamic quality adjustment |

### Color Palette
| Name | Hex | RGB | Usage |
|------|-----|-----|-------|
| Fire Chrome Red | #FF1744 | (255, 23, 68) | Logo, structures, highlights |
| Plasma Teal | #00E5FF | (0, 229, 255) | Accents, holograms, particles |
| Void Black | #000000 | (0, 0, 0) | Backgrounds, abysses |
| Molten Orange | #FF9100 | (255, 145, 0) | Highlights, lava cracks |
| Gunmetal Gray | #263238 | (38, 50, 56) | Floors, bases |

### Audio System
- **Engine**: FMOD Studio integration
- **Channels**: Ambient, Voice Over, SFX
- **Features**: 
  - Dynamic BPM based on player count
  - Spatial 3D audio
  - Voice modulation for authority
  - Snapshot system (Private/Public modes)

## ⚡ Performance

### Optimization Techniques
1. **LOD Groups** - 4 levels (LOD0-3) on all meshes
2. **Occlusion Culling** - Baked culling data
3. **Static Batching** - All non-moving objects
4. **GPU Instancing** - Materials with instancing enabled
5. **Texture Atlasing** - Combined textures where possible
6. **Lazy Loading** - Scripts activate on proximity
7. **Dynamic Quality** - Adjusts based on frame rate

### Quest Optimization
- Mobile shaders only
- Reduced particle counts
- No real-time reflections
- Lightmap baking instead of dynamic GI
- Simplified collision meshes
- Maximum 200 draw calls

### PC Optimization
- HDRP/URP support
- Real-time reflections
- Post-processing stack
- High-quality shadows
- Anti-aliasing 8x
- Maximum 500 draw calls

## 🛠️ Development

### UdonSharp Scripts

#### Managers
- **WorldManager.cs** - Global world state, private/public toggle
- **AudioManager.cs** - Audio playback and dynamic mixing
- **PerformanceOptimizer.cs** - LOD and quality management

#### Behaviors
- **ZoneTeleporter.cs** - Inter-zone teleportation
- **AIChatPod.cs** - AI companion interaction
- **InfiniteVoid.cs** - Void safety system
- **CanvasEditor.cs** - Holographic design interface
- **HighScoreBoard.cs** - Leaderboard and scoring

### Material System
All materials follow the color palette:
- **FireChromeRed.mat** - Metallic emissive red
- **PlasmaTeal.mat** - Shader graph with fresnel
- **VoidBlack.mat** - Pure black unlit
- **Gunmetal.mat** - Rough metallic gray

See `Assets/Materials/Palette/` for detailed configurations.

### Prefab System
Modular zone design:
- Drag-and-drop prefabs
- Self-contained with scripts
- LOD groups included
- Performance optimized

### Testing Workflow
1. **Editor Testing** - Play mode in Unity
2. **Local Build** - VRChat SDK "Build & Test"
3. **Private Upload** - Test with friends
4. **Community Labs** - Public testing period
5. **Public Release** - Full world launch

## 🤝 Contributing

Contributions are welcome! This project is designed for collaborative proliferation.

### How to Contribute
1. Fork the repository
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open Pull Request

### Contribution Guidelines
- Follow UdonSharp best practices
- Maintain performance targets
- Document all public methods
- Test on both PC and Quest
- Include prefab documentation

### Areas for Contribution
- New interactive stations
- Additional AI companion personalities
- Custom shader effects
- Optimization improvements
- Bug fixes
- Documentation improvements

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

```
MIT License

Copyright (c) 2026 Matthew P. Chapdelaine (@dd1_of_x)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files...
```

## 🙏 Acknowledgments

- **VRChat Team** - For the amazing SDK and platform
- **UdonSharp Community** - For tools and support
- **Eric's AI Game Engine** - AI companion inspiration
- **PyEngine3D** - 3D prototype base
- **Metaverse Projects** - Blockchain integration concepts

## 📞 Contact

**Matthew P. Chapdelaine** (Mathias Mindblade)
- GitHub: [@MatthewPChapdelaine](https://github.com/MatthewPChapdelaine)
- Twitter: [@dd1_of_x](https://twitter.com/dd1_of_x)
- Organization: Loporian Industries
- Location: Rumford, ME

## 🚀 Roadmap

### Phase 1: Core Build (Week 1)
- [x] Project structure
- [x] Core manager scripts
- [x] Material system
- [ ] Basic scene layout
- [ ] Entry Throne zone complete
- [ ] Command Nexus basic version

### Phase 2: Features (Week 2)
- [ ] All interactive stations functional
- [ ] AI Companion Pods working
- [ ] Teleportation system
- [ ] Audio system integration
- [ ] Private Mirror testing

### Phase 3: Optimization (Week 3)
- [ ] Performance profiling
- [ ] Quest optimization pass
- [ ] LOD tuning
- [ ] Occlusion baking
- [ ] Final polish

### Phase 4: Launch (Week 4)
- [ ] Community Labs submission
- [ ] Feedback integration
- [ ] Public release
- [ ] Social media promotion

### Future Features
- xAI API integration for live AI chats
- GitHub API for real-time stats
- Blockchain sigil minting
- Multiplayer collaborative design tools
- Substack content sync
- Automated guest design submissions

## 📊 Project Stats

- **Total Scripts**: 6+ UdonSharp behaviors
- **Prefabs**: 10+ modular zones and interactables
- **Materials**: 5 core + variants
- **Target World Size**: 500x500m
- **Player Capacity**: 40 optimized
- **Development Time**: 4 weeks (estimated)

---

**Built with** ❤️ **for the VRChat community**

*"Proliferate in Matt's Lair - Where design manifests reality"*
