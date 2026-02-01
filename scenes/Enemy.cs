using Godot;

public partial class Enemy : CharacterBody2D, Damagable
{
  [Export]
  private int _speed = 300;
  [Export]
  private int _health = 3;

  private Player _player;
  private Slime _slime;
  private PackedScene _onDeathEffect;

  public override void _Ready()
  {
    _player = GetNode<Player>("/root/Game/Player");
    _slime = GetNode<Slime>("Slime");

    _onDeathEffect = GD.Load<PackedScene>("res://smoke_explosion/smoke_explosion.tscn");

    _slime.PlayWalkAnimation();
  }

  public override void _PhysicsProcess(double delta)
  {
    var direction = GlobalPosition.DirectionTo(_player.GlobalPosition);
    Velocity = direction * _speed;

    MoveAndSlide();
  }

  public void TakeDamage()
  {
    _health -= 1;

    _slime.PlayHurtAnimation();

    var smokeExplosion = _onDeathEffect.Instantiate<Node2D>();
    GetParent().AddChild(smokeExplosion);
    smokeExplosion.GlobalPosition = GlobalPosition;

    if (_health <= 0)
    {
      Die();
    }
  }

  public void Die()
  {
    QueueFree();
  }
}
