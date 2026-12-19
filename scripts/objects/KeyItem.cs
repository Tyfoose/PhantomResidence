using Godot;

/// <summary>При подборе инвентарь копирует данные до удаления узла.</summary>
public partial class KeyItem : StaticBody3D, ICollectible
{
    [Export] public string KeyId { get; set; } = "door";
    public string CollectibleName => KeyId == "door" ? "Ключ от двери" : "Ключ от дневника";
    public void Collect() => QueueFree();
}
