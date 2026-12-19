using Godot;

// Записка, которую можно прочитать и подобрать.
[GlobalClass]
public partial class Note : StaticBody3D, IInteractable, IReadable, ICollectible
{
    // Название объекта для подсказки игроку.
    public string InteractionName => "Прочитать записку";

    // Название предмета в инвентаре.
    public string CollectibleName => "Записка";

    // Текст записки.
    [Export]
    public string ReadableText { get; set; } =
        "Привет! Если ты читаешь эту записку, значит, ты нашел мое послание. Будь осторожен.";

    // Взаимодействие с запиской.
    public void Interact()
    {
    }

    // Подбор записки после закрытия окна чтения.
    public void Collect()
    {
        QueueFree();
    }
}
