# Material Configuration: Fire Chrome Red

## Overview
The primary accent material for Matt's Lair - a highly reflective metallic red with strong emissive properties. Used for the logo, structural accents, and portal frames.

## Material Properties

### Base Settings
- **Shader**: Standard (Built-in) or Lit (HDRP/URP)
- **Rendering Mode**: Opaque
- **Color Space**: Linear

### Albedo/Base Color
- **Color**: #FF1744 (255, 23, 68)
- **RGB**: (1.0, 0.09, 0.26)
- **Texture**: None (pure color)

### Metallic/Smoothness
- **Metallic**: 1.0 (fully metallic)
- **Smoothness**: 0.9 (highly reflective)
- **Metallic Map**: None

### Emission
- **Enabled**: Yes
- **Color**: #FF1744 (same as base)
- **Intensity**: 2.0 (HDR)
- **HDR Color**: (2.0, 0.18, 0.52, 1.0)
- **Global Illumination**: Baked

### Normal Map
- **Texture**: None (smooth surface)
- **Strength**: N/A

### Occlusion
- **Map**: None
- **Strength**: 1.0

## Advanced Settings

### Rendering
- **Enable GPU Instancing**: Yes
- **Double Sided**: No
- **Priority**: 0

### Quality Settings
- **PC**: Full quality
- **Quest**: Reduced emission (1.0 instead of 2.0)

## Usage Examples
- Logo monument main structure
- Portal frame highlights
- Interactive button accents
- Warning indicators
- Energy flow effects

## Performance Impact
- **Shader Complexity**: Low (Standard shader)
- **Texture Memory**: 0 KB (no textures)
- **Draw Calls**: Instanced (efficient)

## Variants

### Fire Chrome Red - Dim
- Emission Intensity: 1.0
- Use Case: Background elements

### Fire Chrome Red - Bright
- Emission Intensity: 3.0
- Use Case: Key focus elements

### Fire Chrome Red - Pulsing
- Animated emission via Udon
- Use Case: Interactive elements

## Shader Code (Optional Custom)
```hlsl
// Custom emission pulse shader
Shader "MattsLair/FireChromeRedPulse"
{
    Properties
    {
        _Color ("Color", Color) = (1,0.09,0.26,1)
        _EmissionStrength ("Emission Strength", Range(0, 5)) = 2.0
        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        
        fixed4 _Color;
        float _EmissionStrength;
        float _PulseSpeed;
        
        struct Input
        {
            float2 uv_MainTex;
        };
        
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            o.Albedo = _Color.rgb;
            o.Metallic = 1.0;
            o.Smoothness = 0.9;
            
            // Pulsing emission
            float pulse = sin(_Time.y * _PulseSpeed) * 0.5 + 0.5;
            o.Emission = _Color.rgb * _EmissionStrength * (0.5 + pulse * 0.5);
        }
        ENDCG
    }
    FallBack "Standard"
}
```

## Integration
1. Create material in Assets/Materials/Palette/
2. Name: "FireChromeRed.mat"
3. Apply to logo mesh renderer
4. Adjust emission in lighting bake
5. Test on both PC and Quest builds
