using Godot;

// Окно для отображения текста книг и записок.
[GlobalClass]
public partial class ReadableWindow : CanvasLayer
{
    private Panel _panel = null!;
    private Label _textLabel = null!;
    private Button _closeButton = null!;

    // Событие закрытия окна.
    [Signal]
    public delegate void ClosedEventHandler();

    public override void _Ready()
    {
        // Получаем элементы интерфейса.
        _panel = GetNode<Panel>("Panel");
        _textLabel = GetNode<Label>("Panel/TextLabel");
        _closeButton = GetNode<Button>("Panel/CloseButton");

        // Настраиваем расположение панели.
        _panel.SetAnchorsPreset(Control.LayoutPreset.Center);
        _panel.OffsetLeft = -350;
        _panel.OffsetTop = -200;
        _panel.OffsetRight = 350;
        _panel.OffsetBottom = 200;

        // Настраиваем область текста.
        _textLabel.Position = new Vector2(30, 30);
        _textLabel.Size = new Vector2(640, 280);
        _textLabel.AutowrapMode = TextServer.AutowrapMode.Word;

        // Настраиваем кнопку закрытия.
        _closeButton.Text = "Закрыть";
        _closeButton.Position = new Vector2(250, 330);
        _closeButton.Size = new Vector2(150, 40);

        // Подключаем закрытие окна.
        _closeButton.Pressed += CloseWindow;

        // При запуске окно скрыто.
        Hide();
    }

    // Показывает переданный текст.
    public void ShowText(string text)
    {
        _textLabel.Text = text;
        Show();
    }

    // Закрывает окно и сообщает об этом игроку.
    public void CloseWindow()
    {
        Hide();
        EmitSignal(SignalName.Closed);
    }
}
