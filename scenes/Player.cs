using Godot;

public partial class Player : CharacterBody2D, Damagable
{
  [Signal]
  private delegate void HealthDepletedEventHandler();

  private HappyBoo _boo;
  private Area2D _hitBox;
  private ProgressBar _hpBar;

  private const double _DAMAGE_RATE = 15.0;

  [Export]
  private double _maxHealth = 100.0;
  [Export]
  private double _currentHealth = 100.0;
  [Export]
  private int _speed = 600;

  private bool _isDead = false;


  public override void _Ready()
  {
    _boo = GetNode<HappyBoo>("HappyBoo");
    _hitBox = GetNode<Area2D>("HitBox");
    _hpBar = GetNode<ProgressBar>("HPBar");

    _currentHealth = _maxHealth;
    _hpBar.MaxValue = _maxHealth;
  }

  public override void _PhysicsProcess(double delta)
  {
    var direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
    Velocity = direction * _speed;
    MoveAndSlide();

    _Animate();
    _TakeDamage(delta);
  }

  private void _Animate()
  {
    if (Velocity.Length() > 0)
    {
      _boo.PlayWalkAnimation();
      return;
    }

    _boo.PlayIdleAnimation();
  }

  public void TakeDamage()
  {

  }

  private void _TakeDamage(double delta)
  {
    var overlappingEnemies = _hitBox.GetOverlappingBodies();

    if (overlappingEnemies.Count > 0)
    {
      GD.Print($"overlappingEnemies: {overlappingEnemies.Count}");
      _currentHealth -= _DAMAGE_RATE * overlappingEnemies.Count * delta;
      _hpBar.Value = _currentHealth;
    }

    if (_currentHealth <= 0 && !_isDead)
    {
      _isDead = true;
      EmitSignal(SignalName.HealthDepleted);
    }
  }
}
