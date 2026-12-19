using Godot;
using System.Collections.Generic;

/// <summary>Адаптация Area3D из base-defense. Сфера отбирает кандидатов, узкий ShapeCast проверяет заслон.</summary>
[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    [Export] public float Radius { get; set; } = 4.5f;
    private readonly List<Node3D> _targets = new();
    private ShapeCast3D _sight;

    public override void _Ready()
    {
        CollisionLayer = 0;
        Monitorable = false;
        ((SphereShape3D)GetNode<CollisionShape3D>("CollisionShape3D").Shape).Radius = Radius;
        _sight = GetNode<ShapeCast3D>("Sight");
        _sight.AddException(GetParent<GhostEnemy>());
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body is IDamageable && body != GetParent()) _targets.Add(body);
    }

    private void OnBodyExited(Node3D body) => _targets.Remove(body);

    // Луч направлен в центр формы, в том числе у повёрнутых дверей.
    public Node3D GetNearestTarget()
    {
        _targets.RemoveAll(t => !IsInstanceValid(t) || t.IsQueuedForDeletion());
        Node3D nearest = null;
        float bestDistance = float.MaxValue;
        foreach (var target in _targets)
        {
            if (target is ILockable gate && gate.IsLocked || ((IDamageable)target).Health <= 0) continue;
            var center = target.GetNode<CollisionShape3D>("CollisionShape3D").GlobalPosition;
            _sight.TargetPosition = _sight.ToLocal(center);
            _sight.ForceShapecastUpdate();
            if (!_sight.IsColliding() || _sight.GetCollider(0) != target) continue;
            if (target is Player) return target;
            float distance = GlobalPosition.DistanceSquaredTo(center);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = target;
            }
        }
        return nearest;
    }
}
