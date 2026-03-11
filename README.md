# ✨ Particle FX Sandbox — Godot 4.x (C#)

An interactive 2D particle effects playground for prototyping and previewing GPU particle systems. Includes 6 pre-built effects with real-time parameter tweaking.

![Godot 4.x](https://img.shields.io/badge/Godot-4.2-478CBF?logo=godotengine&logoColor=white)
![C#](https://img.shields.io/badge/C%23-.NET%206-512BD4?logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green)

---

## Included Effects

| Effect | Type | Technique |
|--------|------|-----------|
| 🔥 Fire | Continuous | Upward emission, warm gradient, scale curve |
| 🌧️ Rain | Continuous | Box emission, downward sheet, wind drift |
| 💥 Explosion | One-shot | Full explosiveness, angular velocity, debris |
| ✨ Magic Sparkle | Continuous | Ring emission, purple→cyan color shift |
| ❄️ Snow | Continuous | Turbulence-driven drift, gentle fall |
| 💨 Smoke | Continuous | Turbulence, expanding scale curve, low opacity |

---

## Controls

| Action | Input |
|--------|-------|
| Cycle Effects | ← → Arrow Keys |
| Position / Spawn | Left Click |
| Adjust Scale | Scale Slider |
| Adjust Speed | Speed Slider |
| Adjust Amount | Amount Slider |

One-shot effects (Explosion) spawn a new instance at each click position. Continuous effects reposition on click.

---

## Project Structure

```
├── Scenes/
│   └── Main.tscn
├── Scripts/
│   ├── SandboxController.cs       # Main controller, UI, input handling
│   └── ParticleEffectFactory.cs   # Factory creating all effects in code
├── project.godot
└── ParticleFxSandbox.csproj
```

---

## Architecture

All particle effects are created **entirely in code** — no scene dependencies, no texture assets. This demonstrates:

- `ParticleProcessMaterial` configuration (direction, spread, velocity, gravity, damping)
- `GradientTexture1D` for color ramps over particle lifetime
- `CurveTexture` for scale curves
- Emission shapes (Sphere, Box, Ring)
- Turbulence for organic motion (snow, smoke)
- One-shot vs continuous emission modes
- Runtime parameter modification

### Adding New Effects

1. Add a static method to `ParticleEffectFactory.cs` returning `GpuParticles2D`
2. Register it in `SandboxController.RegisterEffects()`

```csharp
// In ParticleEffectFactory.cs
public static GpuParticles2D CreateMyEffect(Vector2 position)
{
    var particles = new GpuParticles2D();
    particles.Position = position;
    // Configure your effect...
    return particles;
}

// In SandboxController.cs
_effects.Add(new("🌀 My Effect", "Description here.", ParticleEffectFactory.CreateMyEffect, false));
```

---

## Use Cases

- **Prototyping** — quickly test particle ideas before integrating into a game
- **Learning** — study how GPU particle parameters interact
- **Asset creation** — use as a starting point for game-ready effects
- **Reference** — copy factory methods directly into your project

---

## License

MIT — use freely in your projects.
