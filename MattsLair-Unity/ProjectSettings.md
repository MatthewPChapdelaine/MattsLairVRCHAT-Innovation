# Matt's Lair - Unity Project Settings

## Unity Version
- **Unity**: 2022.3.42f1 LTS
- **VRChat SDK**: 3.9.0 (SDK3 Worlds)
- **UdonSharp**: 1.1.2+
- **Photon PUN**: 2 (VRChat bundled)

## Build Targets
- **PC**: High/Medium/Extreme quality settings
- **Quest**: 72 FPS target with mobile shaders
- **Mirror Config**: Performance (private), Medium (public)

## Layers Configuration
- Default
- UI
- Transparent
- Void (culling layer)
- TinkerLayer (dynamic objects)

## Quality Settings
### Custom "LairMax" Profile
- **Pixel Light Count**: 1
- **Anti-Aliasing**: 8x
- **VSync**: Off
- **Shadow Quality**: Soft Shadows
- **Texture Quality**: Full Res

## Performance Targets
| Metric | Target | Implementation |
|--------|--------|----------------|
| Tris | <2M | LODs, OcclusionCulling |
| Materials | <100 unique | Atlas 2048x, Shared materials |
| Draw Calls | <500 PC / <200 Quest | GPU Instancing |
| Physics | <50 Colliders active | LayerCulling, Trigger-only |
| Scripts | <50 Udon active | LazyLoad triggers |
| Particles | <10k | GPU instanced, bounds culling |

## Color Palette
| Color | Hex | Use |
|-------|-----|-----|
| Void Black | #000000 | Backgrounds, abysses |
| Fire Chrome Red | #FF1744 | Logo/structures, emissive glow |
| Plasma Teal | #00E5FF | Accents, particles, holograms |
| Molten Orange | #FF9100 | Highlights, lava cracks |
| Gunmetal Gray | #263238 | Bases, floors |
