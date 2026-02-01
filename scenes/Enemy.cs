using Godot;

public partial class Enemy : CharacterBody2D, Damagable
{
  [Export]
  private int _speed = 300;

  private Player _player;

  public override void _Ready()
  {
    _player = GetNode<Player>("/root/Game/Player");
  }

  public override void _PhysicsProcess(double delta)
  {
    var direction = GlobalPosition.DirectionTo(_player.GlobalPosition);
    Velocity = direction * _speed;

    MoveAndSlide();
  }

  public void TakeDamage()
  {
    GD.Print("Enemy took damage damage");
  }
}
