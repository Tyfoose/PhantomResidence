using Godot;
using System.Collections.Generic;

/// <summary>Хранит данные независимо от времени жизни предметов сцены.</summary>
public partial class Inventory : Node
{
    [Export] public int Rounds { get; private set; } = 8;
    [Export] public int Goal { get; set; } = 8;
    private readonly HashSet<string> _keys = new();
    private readonly Dictionary<string,string> _notes = new();
    public int Count => _notes.Count;
    public bool Has(string id) => _keys.Contains(id);

    public bool SpendRound()
    {
        if (Rounds <= 0) return false;
        Rounds--;
        return true;
    }

    // Защита от второго события ввода в одном кадре.
    public void Store(ICollectible item)
    {
        if (item is not Node node || !IsInstanceValid(node) || node.IsQueuedForDeletion()) return;
        switch (item)
        {
            case Note note: _notes.TryAdd(note.GetPath().ToString(), note.ReadableText); break;
            case KeyItem key: _keys.Add(key.KeyId); break;
            case Ammo ammo: Rounds += ammo.Amount; break;
        }
        item.Collect();
    }
}
