using Godot;
using System;

namespace ParticleFxSandbox;

/// <summary>
/// Factory class that creates various GPU particle effects entirely in code.
/// Each effect demonstrates different particle system techniques.
/// </summary>
public static class ParticleEffectFactory
{
    /// <summary>
    /// Fire effect — upward emission with orange→red gradient and flickering scale.
    /// </summary>
    public static GpuParticles2D CreateFire(Vector2 position)
    {
        var particles = new GpuParticles2D();
        particles.Position = position;
        particles.Amount = 80;
        particles.Lifetime = 1.2;
        particles.Preprocess = 0.5;
        particles.SpeedScale = 1.0;
        particles.Explosiveness = 0.0f;

        var mat = new ParticleProcessMaterial();
        mat.Direction = new Vector3(0, -1, 0);
        mat.Spread = 25f;
        mat.InitialVelocityMin = 60f;
        mat.InitialVelocityMax = 120f;
        mat.Gravity = new Vector3(0, -40, 0);
        mat.ScaleMin = 3f;
        mat.ScaleMax = 8f;
        mat.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere;
        mat.EmissionSphereRadius = 12f;

        // Color gradient: bright yellow → orange → dark red → transparent
        var gradient = new Gradient();
        gradient.Colors = new[]
        {
            new Color(1f, 0.95f, 0.3f, 1f),
            new Color(1f, 0.5f, 0.05f, 0.9f),
            new Color(0.8f, 0.15f, 0.0f, 0.6f),
            new Color(0.3f, 0.05f, 0.0f, 0f)
        };
        gradient.Offsets = new[] { 0f, 0.3f, 0.7f, 1f };
        var colorRamp = new GradientTexture1D();
        colorRamp.Gradient = gradient;
        mat.ColorRamp = colorRamp;

        // Scale curve: grow then shrink
        var scaleCurve = new CurveTexture();
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 0.2f));
        curve.AddPoint(new Vector2(0.2f, 1.0f));
        curve.AddPoint(new Vector2(0.8f, 0.6f));
        curve.AddPoint(new Vector2(1, 0));
        scaleCurve.Curve = curve;
        mat.ScaleCurve = scaleCurve;

        particles.ProcessMaterial = mat;
        return particles;
    }

    /// <summary>
    /// Rain effect — downward sheet of blue-white particles with slight wind.
    /// </summary>
    public static GpuParticles2D CreateRain(Vector2 position)
    {
        var particles = new GpuParticles2D();
        particles.Position = position;
        particles.Amount = 200;
        particles.Lifetime = 1.5;
        particles.Preprocess = 1.0;

        var mat = new ParticleProcessMaterial();
        mat.Direction = new Vector3(0.15f, 1, 0);
        mat.Spread = 5f;
        mat.InitialVelocityMin = 400f;
        mat.InitialVelocityMax = 500f;
        mat.Gravity = new Vector3(20, 200, 0);
        mat.ScaleMin = 1f;
        mat.ScaleMax = 2f;
        mat.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box;
        mat.EmissionBoxExtents = new Vector3(640, 0, 0);

        var gradient = new Gradient();
        gradient.Colors = new[]
        {
            new Color(0.6f, 0.75f, 1f, 0f),
            new Color(0.6f, 0.75f, 1f, 0.5f),
            new Color(0.5f, 0.65f, 0.9f, 0.3f),
            new Color(0.4f, 0.55f, 0.8f, 0f)
        };
        gradient.Offsets = new[] { 0f, 0.1f, 0.8f, 1f };
        var colorRamp = new GradientTexture1D();
        colorRamp.Gradient = gradient;
        mat.ColorRamp = colorRamp;

        particles.ProcessMaterial = mat;
        return particles;
    }

    /// <summary>
    /// Explosion — burst of particles in all directions with debris.
    /// </summary>
    public static GpuParticles2D CreateExplosion(Vector2 position)
    {
        var particles = new GpuParticles2D();
        particles.Position = position;
        particles.Amount = 60;
        particles.Lifetime = 0.8;
        particles.OneShot = true;
        particles.Explosiveness = 1.0f;

        var mat = new ParticleProcessMaterial();
        mat.Direction = new Vector3(0, 0, 0);
        mat.Spread = 180f;
        mat.InitialVelocityMin = 150f;
        mat.InitialVelocityMax = 400f;
        mat.Gravity = new Vector3(0, 300, 0);
        mat.Damping = 2f;
        mat.ScaleMin = 2f;
        mat.ScaleMax = 6f;
        mat.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere;
        mat.EmissionSphereRadius = 4f;
        mat.AngularVelocityMin = -360f;
        mat.AngularVelocityMax = 360f;

        var gradient = new Gradient();
        gradient.Colors = new[]
        {
            new Color(1f, 1f, 0.8f, 1f),
            new Color(1f, 0.6f, 0.1f, 1f),
            new Color(0.6f, 0.2f, 0.05f, 0.7f),
            new Color(0.2f, 0.1f, 0.05f, 0f)
        };
        gradient.Offsets = new[] { 0f, 0.15f, 0.5f, 1f };
        var colorRamp = new GradientTexture1D();
        colorRamp.Gradient = gradient;
        mat.ColorRamp = colorRamp;

        var scaleCurve = new CurveTexture();
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 0.5f));
        curve.AddPoint(new Vector2(0.1f, 1.0f));
        curve.AddPoint(new Vector2(1, 0));
        scaleCurve.Curve = curve;
        mat.ScaleCurve = scaleCurve;

        particles.ProcessMaterial = mat;
        return particles;
    }

    /// <summary>
    /// Magic sparkles — orbiting particles with purple-cyan color shift.
    /// </summary>
    public static GpuParticles2D CreateMagicSparkle(Vector2 position)
    {
        var particles = new GpuParticles2D();
        particles.Position = position;
        particles.Amount = 50;
        particles.Lifetime = 2.0;

        var mat = new ParticleProcessMaterial();
        mat.Direction = new Vector3(0, -1, 0);
        mat.Spread = 180f;
        mat.InitialVelocityMin = 20f;
        mat.InitialVelocityMax = 60f;
        mat.Gravity = new Vector3(0, -20, 0);
        mat.ScaleMin = 1f;
        mat.ScaleMax = 4f;
        mat.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Ring;
        mat.EmissionRingRadius = 60f;
        mat.EmissionRingInnerRadius = 30f;
        mat.EmissionRingHeight = 0f;
        mat.EmissionRingAxis = new Vector3(0, 0, 1);

        var gradient = new Gradient();
        gradient.Colors = new[]
        {
            new Color(0.4f, 0.2f, 1f, 0f),
            new Color(0.6f, 0.3f, 1f, 0.9f),
            new Color(0.2f, 0.8f, 1f, 0.7f),
            new Color(0.3f, 0.9f, 0.8f, 0f)
        };
        gradient.Offsets = new[] { 0f, 0.2f, 0.7f, 1f };
        var colorRamp = new GradientTexture1D();
        colorRamp.Gradient = gradient;
        mat.ColorRamp = colorRamp;

        var scaleCurve = new CurveTexture();
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 0));
        curve.AddPoint(new Vector2(0.15f, 1.0f));
        curve.AddPoint(new Vector2(0.5f, 0.7f));
        curve.AddPoint(new Vector2(1, 0));
        scaleCurve.Curve = curve;
        mat.ScaleCurve = scaleCurve;

        particles.ProcessMaterial = mat;
        return particles;
    }

    /// <summary>
    /// Snow — gentle falling particles with slight horizontal drift.
    /// </summary>
    public static GpuParticles2D CreateSnow(Vector2 position)
    {
        var particles = new GpuParticles2D();
        particles.Position = position;
        particles.Amount = 120;
        particles.Lifetime = 4.0;
        particles.Preprocess = 3.0;

        var mat = new ParticleProcessMaterial();
        mat.Direction = new Vector3(0, 1, 0);
        mat.Spread = 10f;
        mat.InitialVelocityMin = 30f;
        mat.InitialVelocityMax = 70f;
        mat.Gravity = new Vector3(0, 20, 0);
        mat.ScaleMin = 1.5f;
        mat.ScaleMax = 4f;
        mat.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box;
        mat.EmissionBoxExtents = new Vector3(640, 0, 0);

        // Turbulence for gentle drift
        mat.TurbulenceEnabled = true;
        mat.TurbulenceNoiseSpeed = new Vector3(0.3f, 0.1f, 0);
        mat.TurbulenceNoiseStrength = 4f;
        mat.TurbulenceNoiseScale = 6f;
        mat.TurbulenceInfluenceMin = 0.3f;
        mat.TurbulenceInfluenceMax = 0.6f;

        var gradient = new Gradient();
        gradient.Colors = new[]
        {
            new Color(0.9f, 0.92f, 1f, 0f),
            new Color(0.9f, 0.92f, 1f, 0.6f),
            new Color(0.85f, 0.88f, 0.95f, 0.4f),
            new Color(0.8f, 0.85f, 0.95f, 0f)
        };
        gradient.Offsets = new[] { 0f, 0.1f, 0.85f, 1f };
        var colorRamp = new GradientTexture1D();
        colorRamp.Gradient = gradient;
        mat.ColorRamp = colorRamp;

        particles.ProcessMaterial = mat;
        return particles;
    }

    /// <summary>
    /// Smoke — slow, drifting particles that expand and fade.
    /// </summary>
    public static GpuParticles2D CreateSmoke(Vector2 position)
    {
        var particles = new GpuParticles2D();
        particles.Position = position;
        particles.Amount = 40;
        particles.Lifetime = 3.0;
        particles.Preprocess = 1.0;

        var mat = new ParticleProcessMaterial();
        mat.Direction = new Vector3(0, -1, 0);
        mat.Spread = 20f;
        mat.InitialVelocityMin = 20f;
        mat.InitialVelocityMax = 50f;
        mat.Gravity = new Vector3(15, -30, 0);
        mat.ScaleMin = 4f;
        mat.ScaleMax = 10f;
        mat.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere;
        mat.EmissionSphereRadius = 8f;

        mat.TurbulenceEnabled = true;
        mat.TurbulenceNoiseSpeed = new Vector3(0.5f, 0.2f, 0);
        mat.TurbulenceNoiseStrength = 3f;
        mat.TurbulenceNoiseScale = 8f;
        mat.TurbulenceInfluenceMin = 0.2f;
        mat.TurbulenceInfluenceMax = 0.5f;

        var gradient = new Gradient();
        gradient.Colors = new[]
        {
            new Color(0.3f, 0.3f, 0.35f, 0f),
            new Color(0.3f, 0.3f, 0.35f, 0.3f),
            new Color(0.25f, 0.25f, 0.3f, 0.15f),
            new Color(0.2f, 0.2f, 0.25f, 0f)
        };
        gradient.Offsets = new[] { 0f, 0.15f, 0.6f, 1f };
        var colorRamp = new GradientTexture1D();
        colorRamp.Gradient = gradient;
        mat.ColorRamp = colorRamp;

        var scaleCurve = new CurveTexture();
        var curve = new Curve();
        curve.AddPoint(new Vector2(0, 0.3f));
        curve.AddPoint(new Vector2(0.3f, 0.8f));
        curve.AddPoint(new Vector2(1, 1.0f));
        scaleCurve.Curve = curve;
        mat.ScaleCurve = scaleCurve;

        particles.ProcessMaterial = mat;
        return particles;
    }
}
