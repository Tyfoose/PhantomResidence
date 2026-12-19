// Интерфейс для объектов, содержимое которых можно прочитать.
public interface IReadable
{
    // Текст, который должен увидеть игрок.
    string ReadableText { get; }
}
