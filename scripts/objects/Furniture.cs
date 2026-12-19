using Godot;

// Скрипт разрушаемой мебели.
[GlobalClass]
public partial class Furniture : StaticBody3D, IDamageable
{
    // Максимальное здоровье мебели.
    [Export] public int MaxHealth = 100;

    // Текущее здоровье мебели.
    public int Health { get; private set; }

    // Узлы, управляющие эффектами.
    private AnimationPlayer _animationPlayer = null!;
    private AudioStreamPlayer3D _audioPlayer = null!;
    private GpuParticles3D _particles = null!;

    // Состояние разрушения.
    private bool _isDestroyed = false;

    public override void _Ready()
    {
        // Получаем дочерние узлы.
        _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        _audioPlayer = GetNode<AudioStreamPlayer3D>("AudioStreamPlayer3D");
        _particles = GetNode<GpuParticles3D>("GPUParticles3D");

        // Устанавливаем начальное здоровье.
        Health = MaxHealth;

        // Подключаем событие завершения анимации.
        _animationPlayer.AnimationFinished += OnAnimationFinished;
    }

    // Нанесение урона мебели.
    public void TakeDamage(int amount)
    {
        // Проверяем корректность урона и состояние мебели.
        if (amount <= 0 || _isDestroyed)
            return;

        // Уменьшаем здоровье.
        Health -= amount;
        Health = Mathf.Max(Health, 0);

        // Проверяем, разрушена ли мебель.
        if (Health <= 0)
        {
            DestroyFurniture();
        }
        else
        {
            // Проигрываем анимацию получения удара.
            _animationPlayer.Play("Hit");
        }
    }

    // Запуск разрушения мебели.
    private void DestroyFurniture()
    {
        _isDestroyed = true;

        // Проигрываем анимацию разрушения.
        _animationPlayer.Play("Destroy");

        // Воспроизводим звук разрушения.
        if (_audioPlayer.Stream != null)
            _audioPlayer.Play();

        // Запускаем частицы.
        _particles.Restart();
        _particles.Emitting = true;
    }

    // Обработка завершения анимации.
    private void OnAnimationFinished(StringName animationName)
    {
        // Удаляем мебель после завершения разрушения.
        if (animationName == "Destroy")
            QueueFree();
    }
}
