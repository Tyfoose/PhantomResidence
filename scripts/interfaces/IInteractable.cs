// Общий интерфейс для объектов, с которыми взаимодействует игрок.
public interface IInteractable
{
    // Название объекта для отображения на экране.
    string InteractionName { get; }

    // Метод взаимодействия с объектом.
    void Interact();
}
