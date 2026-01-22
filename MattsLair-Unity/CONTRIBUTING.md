# Contributing to Matt's Lair

Thank you for your interest in contributing to Matt's Lair! This document provides guidelines for contributing to this VRChat world project.

## 🎯 Vision

Matt's Lair aims to be a proliferation engine - a space that empowers creators, showcases AI integration, and provides tools for personal and collaborative growth in VRChat.

## 🤝 How to Contribute

### 1. Types of Contributions

We welcome:
- **Bug Fixes**: Resolve issues in existing code
- **Performance Improvements**: Optimize scripts, meshes, or materials
- **New Features**: Add stations, zones, or interactables
- **Documentation**: Improve guides and code documentation
- **Assets**: Contribute models, textures, or audio
- **Testing**: Report bugs and provide feedback

### 2. Getting Started

1. **Fork the repository**
   ```bash
   git clone https://github.com/MatthewPChapdelaine/matts-lair-vrchat.git
   ```

2. **Create a branch**
   ```bash
   git checkout -b feature/your-feature-name
   ```

3. **Make your changes**
   - Follow code style guidelines
   - Test thoroughly
   - Document your work

4. **Commit with clear messages**
   ```bash
   git commit -m "Add: New AI companion personality"
   ```

5. **Push and create Pull Request**
   ```bash
   git push origin feature/your-feature-name
   ```

## 📝 Code Style Guidelines

### C# / UdonSharp

```csharp
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Brief description of what this script does
/// </summary>
public class ExampleScript : UdonSharpBehaviour
{
    [Header("Configuration")]
    [Tooltip("Description of this field")]
    public float exampleValue = 1.0f;
    
    // Private variables
    private VRCPlayerApi localPlayer;
    
    void Start()
    {
        // Initialization
        localPlayer = Networking.LocalPlayer;
    }
    
    /// <summary>
    /// Public method description
    /// </summary>
    public void PublicMethod()
    {
        // Implementation
        Debug.Log("[ExampleScript] Method called");
    }
    
    /// <summary>
    /// Private method description
    /// </summary>
    private void PrivateMethod()
    {
        // Implementation
    }
}
```

**Key Points:**
- Use clear, descriptive names
- Add XML documentation comments
- Use [Header] and [Tooltip] attributes
- Include debug logs with script name prefix
- Follow Unity/VRChat naming conventions

### Naming Conventions

- **Scripts**: PascalCase (e.g., `WorldManager.cs`)
- **Variables**: camelCase (e.g., `playerCount`)
- **Constants**: UPPER_SNAKE_CASE (e.g., `MAX_PLAYERS`)
- **Public Fields**: camelCase with [SerializeField]
- **Private Fields**: camelCase with underscore prefix (optional)

## 🎨 Asset Guidelines

### 3D Models
- **Format**: .fbx or .blend
- **Triangles**: Keep below targets (see performance)
- **LODs**: Include 4 levels (LOD0-3)
- **Pivot**: Set to logical origin
- **Scale**: Use Unity units (1 unit = 1 meter)

### Materials
- Follow color palette (Red, Teal, Black, Gray, Orange)
- Enable GPU instancing
- Use shared materials where possible
- Provide both PC and Quest variants

### Textures
- **Max Resolution**: 2048x2048 (most cases)
- **Format**: PNG for transparency, JPG for opaque
- **Compression**: Use Unity's texture import settings
- **Naming**: Descriptive (e.g., `Floor_Albedo.png`)

### Audio
- **Format**: WAV or OGG
- **Sample Rate**: 44.1 kHz
- **Bit Depth**: 16-bit
- **Spatialization**: Mono for 3D audio

## 🔧 Technical Requirements

### Performance Targets
Must maintain these targets after your contribution:

| Metric | PC | Quest |
|--------|-----|-------|
| FPS | 90+ | 72+ |
| Triangles | <2M | <1M |
| Draw Calls | <500 | <200 |
| Materials | <100 | <50 |
| Particles | <10k | <5k |

### Testing Checklist
- [ ] Compiles without errors
- [ ] No console warnings
- [ ] Tested in Unity Play mode
- [ ] Tested in VRChat Build & Test
- [ ] Performance profiled
- [ ] Works on Quest (if applicable)
- [ ] Documentation updated

## 📚 Documentation

### Code Documentation
- Add XML comments to all public methods
- Explain complex logic with inline comments
- Update README if adding major features
- Create/update prefab documentation in `Assets/Prefabs/`

### Commit Messages
Format: `Type: Brief description`

Types:
- **Add**: New feature or asset
- **Fix**: Bug fix
- **Update**: Modify existing feature
- **Remove**: Delete code or assets
- **Docs**: Documentation only
- **Perf**: Performance improvement
- **Refactor**: Code restructuring

Examples:
```
Add: New holographic shader for AI pods
Fix: Teleporter cooldown not resetting
Update: Improved audio manager performance
Docs: Added prefab configuration guide
```

## 🐛 Bug Reports

Use GitHub Issues with this format:

**Title**: Brief description of bug

**Description**:
- What happened
- What you expected
- Steps to reproduce
- Platform (PC/Quest)
- Unity version
- VRChat SDK version

**Screenshots/Logs**: Attach if applicable

## 💡 Feature Requests

Use GitHub Issues with this format:

**Title**: Feature name

**Description**:
- What feature you'd like
- Why it's valuable
- How it fits the vision
- Suggested implementation

**Mockups**: Attach if applicable

## 🏆 Recognition

Contributors will be:
- Listed in README.md contributors section
- Credited in world description (major contributions)
- Mentioned in update announcements

## 🚫 What We Don't Accept

- Malicious or harmful code
- Copyright violations
- NSFW content
- Features that significantly hurt performance
- Code that breaks VRChat ToS
- Undocumented changes
- Changes without proper testing

## 📞 Questions?

- **GitHub Issues**: For bugs and features
- **Discussions**: For general questions
- **Twitter**: @dd1_of_x for quick questions
- **VRChat Discord**: For VRChat-specific help

## 📜 License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

**Thank you for helping proliferate Matt's Lair! Together we build the future of VRChat worlds.**
