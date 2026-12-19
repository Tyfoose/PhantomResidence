using Godot;

/// <summary>Выбирает действие по интерфейсам первой цели под прицелом.</summary>
public partial class Interaction : Node
{
    private Player _player;
    private Inventory _bag;
    private Combat _combat;
    private RayCast3D _near, _far;
    private Label _prompt, _status;
    private ReadableWindow _window;
    private ICollectible _pending;
    [Export] public double MessageSeconds { get; set; } = 1.4;
    private double _messageTime;
    public bool Reading => _window.Visible;

    public override void _Ready()
    {
        _player = GetParent<Player>();
        _bag = GetNode<Inventory>("../Inventory");
        _combat = GetNode<Combat>("../Combat");
        _near = GetNode<RayCast3D>("../Camera3D/RayCast3D");
        _far = GetNode<RayCast3D>("../Camera3D/Shot");
        _near.AddException(_player);
        _far.AddException(_player);
        _prompt = GetNode<Label>("../CanvasLayer/CameraLabel");
        _status = GetNode<Label>("../CanvasLayer/LabelItemsNumber");
        _window = GetNode<ReadableWindow>("../ReadableWindow");
        _window.Closed += CloseReading;
        Refresh();
    }

    private void Refresh()
    {
        string keys = (_bag.Has("door") ? "  •  Дверь" : "") + (_bag.Has("journal") ? "  •  Дневник" : "");
        _status.Text = $"Записки  {_bag.Count}/{_bag.Goal}     |     Патроны  {_bag.Rounds}{keys}";
    }

    public override void _Process(double delta)
    {
        if (Reading) { _prompt.Text = ""; return; }
        _messageTime -= delta;
        if (_messageTime > 0) return;
        _prompt.Text = _near.GetCollider() switch
        {
            IInteractable obj => "E   " + obj.InteractionName,
            ICollectible item => "E   " + item.CollectibleName,
            IDamageable => "ЛКМ   Удар",
            _ => ""
        };
    }

    public override void _Input(InputEvent e)
    {
        if (_player.Finished) return;
        if (Reading)
        {
            if (e.IsActionPressed("interact") || e.IsActionPressed("quit"))
            {
                GetViewport().SetInputAsHandled();
                _window.CloseWindow();
            }
            return;
        }
        if (e.IsActionPressed("interact") || e.IsActionPressed("pickup")) UseTarget();
        else if (e.IsActionPressed("attack")) _combat.Strike(_near, _bag, false);
        else if (e.IsActionPressed("shoot")) _combat.Strike(_far, _bag, true);
        else return;
        Refresh();
    }

    private void UseTarget()
    {
        _near.ForceRaycastUpdate();
        var target = _near.GetCollider();
        if (target is ILockable gate && gate.IsLocked &&
            (!_bag.Has(gate.KeyId) || !gate.TryUnlock(gate.KeyId)))
        {
            _prompt.Text = "Заперто. Нужен ключ";
            _messageTime = MessageSeconds;
            return;
        }
        _messageTime = 0;
        if (target is IInteractable obj) obj.Interact();
        if (target is IReadable page)
        {
            _pending = target as ICollectible;
            Input.MouseMode = Input.MouseModeEnum.Visible;
            _window.ShowText(page.ReadableText);
        }
        else if (target is ICollectible item) _bag.Store(item);
    }

    private void CloseReading()
    {
        if (_player.Finished) return;
        if (_pending != null) _bag.Store(_pending);
        _pending = null;
        Refresh();
        Input.MouseMode = Input.MouseModeEnum.Captured;
        if (_bag.Count >= _bag.Goal) _player.Finish(true);
    }

    public void ShowResult(bool won)
    {
        _window.Hide();
        _prompt.Text = "";
        var end = GetNode<Label>("../CanvasLayer/Result");
        end.Text = won ? "ПОБЕДА   /   Все записки собраны" : "ПОРАЖЕНИЕ   /   Призрак настиг вас";
        GetNode<Label>("../CanvasLayer/Help").Text = "Enter   Сыграть снова      Esc   Выход";
        end.Show();
    }
}
