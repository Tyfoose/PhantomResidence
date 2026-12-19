using Godot;

/// <summary>Книга, доступ к тексту которой закрыт до разблокировки.</summary>
public partial class Diary : Book, ILockable
{
    [Export] public string KeyId { get; set; } = "journal";
    public bool IsLocked => KeyId.Length > 0;

    // После открытия замок больше не запрашивает ключ.
    public bool TryUnlock(string id)
    {
        if (!IsLocked) return true;
        if (KeyId != id) return false;
        KeyId = "";
        return true;
    }
}
