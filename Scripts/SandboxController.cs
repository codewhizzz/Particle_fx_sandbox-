using Godot;
using System;
using System.Collections.Generic;

namespace ParticleFxSandbox;

/// <summary>
/// Main sandbox controller. Lets users cycle through particle effects,
/// spawn them on click, and adjust parameters via on-screen sliders.
/// </summary>
public partial class SandboxController : Node2D
{
    private record EffectEntry(string Name, string Description, Func<Vector2, GpuParticles2D> Factory, bool IsOneShot);

    private readonly List<EffectEntry> _effects = new();
    private int _currentIndex;
    private GpuParticles2D _activeEffect;
    private Node2D _effectContainer;

    // UI
    private Label _effectNameLabel;
    private Label _effectDescLabel;
    private Label _hintLabel;
    private Label _fpsLabel;
    private PanelContainer _infoPanel;
    private HSlider _scaleSlider;
    private HSlider _speedSlider;
    private HSlider _amountSlider;
    private Label _scaleValue;
    private Label _speedValue;
    private Label _amountValue;

    public override void _Ready()
    {
        RegisterEffects();
        BuildUI();

        _effectContainer = new Node2D();
        AddChild(_effectContainer);

        SpawnEffect(GetViewportRect().Size / 2);
    }

    private void RegisterEffects()
    {
        _effects.Add(new("🔥 Fire", "Upward emission with warm gradient and flickering scale curve.", ParticleEffectFactory.CreateFire, false));
        _effects.Add(new("🌧️ Rain", "Downward sheet with wind drift. Uses box emission across viewport width.", ParticleEffectFactory.CreateRain, false));
        _effects.Add(new("💥 Explosion", "One-shot burst with high explosiveness. Debris-like angular velocity.", ParticleEffectFactory.CreateExplosion, true));
        _effects.Add(new("✨ Magic Sparkle", "Ring emission with purple→cyan color shift and orbital motion.", ParticleEffectFactory.CreateMagicSparkle, false));
        _effects.Add(new("❄️ Snow", "Gentle fall with turbulence-driven horizontal drift.", ParticleEffectFactory.CreateSnow, false));
        _effects.Add(new("💨 Smoke", "Slow-rising, expanding particles with turbulence and low opacity.", ParticleEffectFactory.CreateSmoke, false));
    }

    public override void _Process(double delta)
    {
        _fpsLabel.Text = $"FPS: {Engine.GetFramesPerSecond()}";

        // Cycle effects
        if (Input.IsActionJustPressed("next_effect"))
        {
            _currentIndex = (_currentIndex + 1) % _effects.Count;
            SpawnEffect(_activeEffect?.Position ?? GetViewportRect().Size / 2);
        }
        if (Input.IsActionJustPressed("prev_effect"))
        {
            _currentIndex = (_currentIndex - 1 + _effects.Count) % _effects.Count;
            SpawnEffect(_activeEffect?.Position ?? GetViewportRect().Size / 2);
        }

        // Click to reposition / retrigger
        if (Input.IsActionJustPressed("spawn_effect"))
        {
            var mousePos = GetGlobalMousePosition();
            if (_effects[_currentIndex].IsOneShot)
            {
                // One-shots: spawn a fresh instance at click position
                SpawnOneShotAt(mousePos);
            }
            else if (_activeEffect != null)
            {
                _activeEffect.Position = mousePos;
            }
        }
    }

    private void SpawnEffect(Vector2 position)
    {
        // Clean up
        foreach (var child in _effectContainer.GetChildren())
            child.QueueFree();

        var entry = _effects[_currentIndex];
        _activeEffect = entry.Factory(position);
        _effectContainer.AddChild(_activeEffect);

        // Update UI
        _effectNameLabel.Text = entry.Name;
        _effectDescLabel.Text = entry.Description;

        // Reset sliders to defaults
        _scaleSlider.Value = 1.0;
        _speedSlider.Value = 1.0;
        _amountSlider.Value = _activeEffect.Amount;

        if (entry.IsOneShot)
            _activeEffect.Restart();
    }

    private void SpawnOneShotAt(Vector2 position)
    {
        var entry = _effects[_currentIndex];
        var fx = entry.Factory(position);
        fx.OneShot = true;
        fx.Emitting = true;
        _effectContainer.AddChild(fx);

        // Auto-cleanup after lifetime
        var timer = GetTree().CreateTimer(fx.Lifetime + 0.5f);
        timer.Timeout += () => fx.QueueFree();
    }

    #region UI

    private void BuildUI()
    {
        var canvas = new CanvasLayer();
        AddChild(canvas);

        // Top-left: effect info
        _infoPanel = new PanelContainer();
        _infoPanel.Position = new Vector2(20, 20);
        var infoStyle = new StyleBoxFlat
        {
            BgColor = new Color(0, 0, 0, 0.55f),
            CornerRadiusBottomLeft = 10, CornerRadiusBottomRight = 10,
            CornerRadiusTopLeft = 10, CornerRadiusTopRight = 10,
            ContentMarginLeft = 16, ContentMarginRight = 16,
            ContentMarginTop = 12, ContentMarginBottom = 12
        };
        _infoPanel.AddThemeStyleboxOverride("panel", infoStyle);

        var infoVbox = new VBoxContainer();
        infoVbox.AddThemeConstantOverride("separation", 6);

        var titleLabel = new Label { Text = "PARTICLE FX SANDBOX" };
        titleLabel.AddThemeFontSizeOverride("font_size", 11);
        titleLabel.AddThemeColorOverride("font_color", new Color(0.45f, 0.5f, 0.65f));
        infoVbox.AddChild(titleLabel);

        _effectNameLabel = new Label { Text = "" };
        _effectNameLabel.AddThemeFontSizeOverride("font_size", 20);
        _effectNameLabel.AddThemeColorOverride("font_color", new Color(0.85f, 0.88f, 0.95f));
        infoVbox.AddChild(_effectNameLabel);

        _effectDescLabel = new Label { Text = "" };
        _effectDescLabel.AddThemeFontSizeOverride("font_size", 12);
        _effectDescLabel.AddThemeColorOverride("font_color", new Color(0.55f, 0.58f, 0.7f));
        _effectDescLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _effectDescLabel.CustomMinimumSize = new Vector2(300, 0);
        infoVbox.AddChild(_effectDescLabel);

        infoVbox.AddChild(new HSeparator());

        // Sliders
        AddSliderRow(infoVbox, "Scale", 0.1, 5.0, 1.0, out _scaleSlider, out _scaleValue);
        AddSliderRow(infoVbox, "Speed", 0.1, 4.0, 1.0, out _speedSlider, out _speedValue);
        AddSliderRow(infoVbox, "Amount", 5, 300, 60, out _amountSlider, out _amountValue);

        _scaleSlider.ValueChanged += (val) => { if (_activeEffect != null) _activeEffect.ScaleAmountRatio = (float)val; _scaleValue.Text = val.ToString("F1"); };
        _speedSlider.ValueChanged += (val) => { if (_activeEffect != null) _activeEffect.SpeedScale = val; _speedValue.Text = val.ToString("F1"); };
        _amountSlider.ValueChanged += (val) => { if (_activeEffect != null) _activeEffect.Amount = (int)val; _amountValue.Text = ((int)val).ToString(); };

        _infoPanel.AddChild(infoVbox);
        canvas.AddChild(_infoPanel);

        // Bottom hint
        _hintLabel = new Label();
        _hintLabel.Text = "← → Cycle Effects  |  Click to Position / Spawn  |  Sliders to Tweak";
        _hintLabel.Position = new Vector2(20, 690);
        _hintLabel.AddThemeFontSizeOverride("font_size", 12);
        _hintLabel.AddThemeColorOverride("font_color", new Color(0.35f, 0.38f, 0.5f));
        canvas.AddChild(_hintLabel);

        // FPS counter
        _fpsLabel = new Label();
        _fpsLabel.Position = new Vector2(1180, 20);
        _fpsLabel.AddThemeFontSizeOverride("font_size", 12);
        _fpsLabel.AddThemeColorOverride("font_color", new Color(0.3f, 0.6f, 0.3f));
        canvas.AddChild(_fpsLabel);
    }

    private void AddSliderRow(VBoxContainer parent, string label, double min, double max, double defaultVal,
        out HSlider slider, out Label valueLabel)
    {
        var hbox = new HBoxContainer();
        hbox.AddThemeConstantOverride("separation", 8);

        var lbl = new Label { Text = label, CustomMinimumSize = new Vector2(60, 0) };
        lbl.AddThemeFontSizeOverride("font_size", 12);
        lbl.AddThemeColorOverride("font_color", new Color(0.6f, 0.62f, 0.72f));
        hbox.AddChild(lbl);

        slider = new HSlider();
        slider.MinValue = min;
        slider.MaxValue = max;
        slider.Value = defaultVal;
        slider.Step = label == "Amount" ? 1.0 : 0.1;
        slider.CustomMinimumSize = new Vector2(160, 0);
        hbox.AddChild(slider);

        valueLabel = new Label { Text = defaultVal.ToString(label == "Amount" ? "F0" : "F1") };
        valueLabel.AddThemeFontSizeOverride("font_size", 12);
        valueLabel.AddThemeColorOverride("font_color", new Color(0.7f, 0.72f, 0.82f));
        valueLabel.CustomMinimumSize = new Vector2(40, 0);
        hbox.AddChild(valueLabel);

        parent.AddChild(hbox);
    }

    #endregion
}
