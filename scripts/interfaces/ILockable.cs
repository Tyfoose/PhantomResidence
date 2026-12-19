/// <summary>Общий контракт замка для разных типов объектов.</summary>
public interface ILockable
{
    string KeyId { get; }
    bool IsLocked { get; }
    bool TryUnlock(string id);
}
