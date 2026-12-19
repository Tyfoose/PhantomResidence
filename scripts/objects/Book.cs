using Godot;

// Книга, с которой можно взаимодействовать и читать её содержимое.
[GlobalClass]
public partial class Book : StaticBody3D, IInteractable, IReadable
{
    // Название взаимодействия для подсказки игроку.
    [Export]
    private string _interactionName = "Книга";

    // Текст, который будет отображаться при чтении.
    [Export(PropertyHint.MultilineText)]
    private string _readableText = "Содержимое книги.";

    // Название, которое увидит игрок.
    public string InteractionName => _interactionName;

    // Текст книги.
    public string ReadableText => _readableText;

    // Взаимодействие с книгой.
    public void Interact()
    {
        // Открытие окна чтения выполняет Interaction.
    }
}
