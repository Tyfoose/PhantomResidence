// Интерфейс для объектов, которые можно подобрать.
public interface ICollectible
{
    // Название подбираемого предмета.
    string CollectibleName { get; }

    // Метод подбора предмета.
    void Collect();
}
