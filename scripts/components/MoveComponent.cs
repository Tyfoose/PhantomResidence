using Godot;

// Компонент движения. Двигает родителя к назначенной точке с заданной скоростью.
[GlobalClass]
public partial class MoveComponent : Node
{
    // Скорость передвижения.
    [Export] public float Speed = 4.0f;

    // На каком расстоянии от цели нужно остановиться.
    [Export] public float StopDistance = 5.0f;

    // Точка, к которой сейчас нужно двигаться. Её назначает хозяин компонента.
    public Vector3 TargetPosition { get; set; } = Vector3.Zero;

    private CharacterBody3D _body;

    public override void _Ready()
    {
        Node parent = GetParent();

        _body = parent as CharacterBody3D;

        if (_body == null)
        {
            GD.PushError(
                $"MoveComponent: родитель '{parent?.Name}' " +
                $"имеет тип '{parent?.GetClass()}', ожидался CharacterBody3D."
            );

            SetPhysicsProcess(false);
            return;
        }

    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 toTarget = TargetPosition - _body.GlobalPosition;
        toTarget.Y = 0.0f;

        if (toTarget.Length() <= StopDistance)
        {
            _body.Velocity = Vector3.Zero;
        }
        else
        {
            Vector3 direction = toTarget.Normalized();
            _body.Velocity = direction * Speed;
            _body.LookAt(_body.GlobalPosition + direction, Vector3.Up);
        }

        _body.MoveAndSlide();
    }
}
