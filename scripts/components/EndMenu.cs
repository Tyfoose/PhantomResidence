using Godot;

/// <summary>Во время паузы после финала доступны только перезапуск и выход.</summary>
public partial class EndMenu : Label
{
    public override void _Input(InputEvent e)
    {
        if (!Visible || !GetTree().Paused) return;
        if (e.IsActionPressed("quit")) GetTree().Quit();
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Enter })
        {
            GetViewport().SetInputAsHandled();
            GetTree().Paused = false;
            GetTree().ReloadCurrentScene();
        }
    }
}
