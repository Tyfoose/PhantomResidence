using Godot;

/// <summary>Ближний удар и отдельный дальний луч камеры.</summary>
public partial class Combat : Node
{
    [Export] public int Damage { get; set; } = 25;
    [Export] public float Cooldown { get; set; } = 0.28f;
    private double _remaining;
    public override void _PhysicsProcess(double delta) => _remaining -= delta;

    public void Strike(RayCast3D ray, Inventory inventory, bool ranged)
    {
        if (_remaining > 0 || (ranged && !inventory.SpendRound())) return;
        _remaining = Cooldown;
        ray.ForceRaycastUpdate();
        if (ray.GetCollider() is IDamageable target) target.TakeDamage(Damage);
        if (!ranged) return;
        var gun = ray.GetNode<Node3D>("../Pistol");
        var origin = gun.Position;
        gun.Position += Vector3.Back * 0.035f;
        CreateTween().TweenProperty(gun, "position", origin, 0.12);
    }
}
