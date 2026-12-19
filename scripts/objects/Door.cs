using Godot;

/// <summary>Подвижная створка. Замок защищает дверь от разрушения.</summary>
[GlobalClass]
public partial class Door : StaticBody3D, IInteractable, IDamageable, ILockable
{
    [Export] public string KeyId { get; set; } = "";
    public bool IsLocked => KeyId.Length > 0;

    // После открытия замок больше не запрашивает ключ.
    public bool TryUnlock(string id)
    {
        if (!IsLocked) return true;
        if (KeyId != id) return false;
        KeyId = "";
        return true;
    }
    [Export] public int MaxHealth { get; set; } = 50;
    public int Health { get; private set; }
    private AnimationPlayer _animation;
    private bool _open;
    public string InteractionName => IsLocked ? "Запертая дверь" : _open ? "Закрыть дверь" : "Открыть дверь";

    public override void _Ready()
    {
        Health = MaxHealth;
        _animation = GetNode<AnimationPlayer>("../../AnimationPlayer");
        // Одна форма отвечает за проход, наведение и урон.
        foreach (var node in GetNode("../Door").FindChildren("*", "StaticBody3D", true, false))
        {
            var body = (StaticBody3D)node;
            body.CollisionLayer = body.CollisionMask = 0;
        }
    }

    public void Interact()
    {
        if (IsLocked || Health <= 0 || _animation.IsPlaying()) return;
        if (_open) _animation.PlayBackwards("Open");
        else _animation.Play("Open");
        _open = !_open;
    }

    public void TakeDamage(int amount)
    {
        if (IsLocked || amount <= 0 || Health <= 0) return;
        Health = Mathf.Max(0, Health - amount);
        if (Health == 0) GetNode("../..").QueueFree();
    }
}
