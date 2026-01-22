# Matt's Lair - Quick Start Guide

## 5-Minute Setup

### 1. Install Prerequisites
- Download Unity Hub: https://unity.com/download
- Install Unity 2022.3.42f1 LTS (Android Build Support)
- Download VRChat Creator Companion: https://vrchat.com/home/download

### 2. Setup VRChat SDK
```bash
# Open VRChat Creator Companion
# Create new World Project (SDK3)
# Or add SDK to existing project
```

### 3. Clone This Project
```bash
git clone https://github.com/MatthewPChapdelaine/matts-lair-vrchat.git
cd matts-lair-vrchat/MattsLair-Unity
```

### 4. Open in Unity
- VRChat Creator Companion → "Add Existing Project"
- Select `MattsLair-Unity` folder
- Click "Open Project"

### 5. Open Main Scene
- In Unity: `Assets/_SceneManagement/MattsLair.unity`
- Press Play to test

## Key Scripts Reference

### WorldManager
```csharp
// Toggle private/public mode
worldManager.TogglePrivateMode();

// Update GitHub stats
worldManager.UpdateGitHubStats(followers, stars);

// Check if owner
bool isOwner = worldManager.IsOwner();
```

### AudioManager
```csharp
// Play welcome audio
audioManager.PlayWelcomeAudio();

// Play manifesto
audioManager.PlayManifesto(0);

// Adjust for player count
audioManager.AdjustBPMForPlayers(playerCount);
```

### ZoneTeleporter
```csharp
// Set on GameObject with:
// - Transform destination
// - AudioManager reference
// Player interacts to teleport
```

### AIChatPod
```csharp
// Summon companion
aiChatPod.SummonCompanion();

// Chat about topic
aiChatPod.ChatAbout("AI companions");

// Dismiss
aiChatPod.DismissCompanion();
```

## Building for VRChat

### Test Locally
1. VRChat SDK → Show Control Panel
2. Authentication tab → Sign in
3. Builder tab → "Build & Test"
4. Launch VRChat in offline mode

### Upload to VRChat
1. VRChat SDK → Show Control Panel
2. Builder tab → "Build & Publish"
3. Fill out world details
4. Upload

## Troubleshooting

### "UdonSharp not found"
- VRChat Creator Companion → Manage Project
- Add UdonSharp package

### "Scripts don't compile"
- Check Console for errors
- Ensure VRChat SDK 3.9.0+
- Reimport all assets

### "Performance issues"
- Check PerformanceOptimizer settings
- Reduce particle counts
- Enable occlusion culling

### "Black screen in void"
- Expected! Void is pure black
- Check InfiniteVoid respawn point set
- Test falling to trigger teleport

## Next Steps

1. Read full README.md
2. Customize materials in `Assets/Materials/Palette/`
3. Modify zone prefabs in `Assets/Prefabs/Zones/`
4. Adjust scripts in `Assets/Scripts/`
5. Test with friends
6. Upload to Community Labs

## Support

- GitHub Issues: https://github.com/MatthewPChapdelaine/matts-lair-vrchat/issues
- VRChat Discord: https://discord.gg/vrchat
- UdonSharp Docs: https://udonsharp.docs.vrchat.com/

## Quick Tips

- **Always save** before building
- **Test in Play mode** first
- **Backup** before major changes
- **Check Console** for errors
- **Profile** performance regularly
- **Keep SDK updated**

---

**Happy building! Proliferate your vision.**
