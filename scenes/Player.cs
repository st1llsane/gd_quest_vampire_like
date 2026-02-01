using Godot;

public partial class Player : CharacterBody2D, Damagable
{
  [Export]
  private int _speed = 600;

  private HappyBoo _boo;

  public override void _Ready()
  {
    _boo = GetNode<HappyBoo>("HappyBoo");
  }

  public override void _PhysicsProcess(double delta)
  {
    var direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
    Velocity = direction * _speed;
    MoveAndSlide();

    _Animate(direction);
  }

  private void _Animate(Vector2 direction)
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
    GD.Print("Player took damage damage");
  }
}
