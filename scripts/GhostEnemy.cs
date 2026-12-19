using Godot;

/// <summary>Призрак выбирает цель. Компоненты отвечают за обзор и перемещение.</summary>
public partial class GhostEnemy : CharacterBody3D, IDamageable
{
    [Export] public Marker2D[] Points { get; set; } = System.Array.Empty<Marker2D>();
    [Export] public float SlowSeconds { get; set; } = 3;
    [Export(PropertyHint.Range, "0,1,0.05")] public float SlowFactor { get; set; } = 0.18f;
    [Export] public float AttackInterval { get; set; } = 1.2f;
    [Export] public int Damage { get; set; } = 20;
    [Export] public float ContactDistance { get; set; } = 0.52f;
    [Export] public float WaitSeconds { get; set; } = 1.3f;
    public int Health => 1;
    public Node3D Target { get; private set; }
    private MoveComponent _move;
    private VisibilityComponent _vision;
    private double _slow, _cooldown, _wait;
    private float _speed;
    private int _point = -1;

    public override void _Ready()
    {
        _move = GetNode<MoveComponent>("MoveComponent");
        _vision = GetNode<VisibilityComponent>("VisibilityComponent");
        _speed = _move.Speed;
        SetAlwaysVisible();
    }

    public void SetAlwaysVisible() => GetNode<Node3D>("Spirit").Show();
    public void SetHidden() => GetNode<Node3D>("Spirit").Hide();

    // Повторное попадание обновляет время эффекта, здоровье остаётся неизменным.
    public void TakeDamage(int amount)
    {
        if (amount > 0) _slow = SlowSeconds;
    }

    public override void _PhysicsProcess(double delta)
    {
        _cooldown -= delta;
        _slow -= delta;
        _move.Speed = _speed * (_slow > 0 ? SlowFactor : 1);
        var previous = Target;
        Target = _vision.GetNearestTarget();
        if (Target == null)
        {
            if (previous != null) _wait = WaitSeconds;
            Patrol(delta);
            return;
        }

        _point = -1;
        var shape = Target.GetNode<CollisionShape3D>("CollisionShape3D");
        _move.TargetPosition = shape.GlobalPosition;
        var local = shape.ToLocal(GlobalPosition);
        local.Y = 0;
        // Измеряем расстояние до поверхности шкафа, а не до его середины.
        if (shape.Shape is BoxShape3D box)
            local -= local.Clamp(-box.Size / 2, box.Size / 2);
        if (local.Length() > ContactDistance) return;
        _move.TargetPosition = GlobalPosition;
        if (Target is Player || _cooldown <= 0)
        {
            ((IDamageable)Target).TakeDamage(Damage);
            _cooldown = AttackInterval;
        }
    }

    // Две координаты маркера соответствуют X и Z квартиры.
    private void Patrol(double delta)
    {
        _wait -= delta;
        if (_wait > 0 || Points.Length == 0)
        {
            _move.TargetPosition = GlobalPosition;
            return;
        }
        if (_point < 0 || GlobalPosition.DistanceTo(_move.TargetPosition) <= _move.StopDistance)
        {
            int offset = GD.RandRange(1, Mathf.Max(1, Points.Length - 1));
            _point = _point < 0 ? GD.RandRange(0, Points.Length - 1) : (_point + offset) % Points.Length;
            Vector2 point = Points[_point].Position;
            _move.TargetPosition = new Vector3(point.X, GlobalPosition.Y, point.Y);
        }
    }
}
