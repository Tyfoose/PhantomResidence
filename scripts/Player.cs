using Godot;

/// <summary>Перемещение от первого лица и итоговое состояние игрока.</summary>
[GlobalClass]
public partial class Player : CharacterBody3D, IDamageable
{
    [Export] public float Speed { get; set; } = 4;
    [Export] public float Sensitivity { get; set; } = 0.002f;
    [Export] public float PitchLimit { get; set; } = 82;
    public int Health { get; private set; } = 1;
    public bool Finished { get; private set; }
    private Camera3D _camera;
    private Interaction _interaction;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Camera3D");
        _interaction = GetNode<Interaction>("Interaction");
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _PhysicsProcess(double delta)
    {
        var input = _interaction.Reading ? Vector2.Zero : Input.GetVector("left","right","forward","backward");
        var v = Basis * new Vector3(input.X, 0, input.Y) * Speed;
        v.Y = Velocity.Y + GetGravity().Y * (float)delta;
        Velocity = v;
        MoveAndSlide();
    }

    public override void _Input(InputEvent e)
    {
        if (Finished || _interaction.Reading) return;
        if (e.IsActionPressed("quit")) GetTree().Quit();
        if (e is not InputEventMouseMotion motion) return;
        RotateY(-motion.Relative.X * Sensitivity);
        float limit = Mathf.DegToRad(PitchLimit);
        _camera.Rotation = new Vector3(Mathf.Clamp(_camera.Rotation.X - motion.Relative.Y * Sensitivity, -limit, limit), 0, 0);
    }

    public void TakeDamage(int amount)
    {
        if (amount > 0) Finish(false);
    }

    // Пауза останавливает и физику, и ввод всех игровых компонентов.
    public void Finish(bool won)
    {
        if (Finished) return;
        Finished = true;
        if (!won) Health = 0;
        _interaction.ShowResult(won);
        Input.MouseMode = Input.MouseModeEnum.Visible;
        GetTree().Paused = true;
    }
}
