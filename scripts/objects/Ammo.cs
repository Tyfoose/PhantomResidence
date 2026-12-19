using Godot;

/// <summary>При подборе инвентарь копирует данные до удаления узла.</summary>
public partial class Ammo : StaticBody3D, ICollectible
{
    [Export] public int Amount { get; set; } = 6;
    public string CollectibleName => $"Патроны +{Amount}";
    public void Collect() => QueueFree();
}
