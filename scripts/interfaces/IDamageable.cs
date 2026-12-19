// Интерфейс для объектов, которые могут получать урон.
public interface IDamageable
{
    // Текущее количество здоровья.
    int Health { get; }

    // Получение урона.
    void TakeDamage(int amount);
}
