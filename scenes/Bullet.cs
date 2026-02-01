using Godot;

public partial class Bullet : Area2D, Projectile
{
  private const int _SPEED = 900;
  private const int _RANGE = 1200;

  private double _traveledDistance = 0.0;

  public override void _PhysicsProcess(double delta)
  {
    var _direction = Vector2.Right.Rotated(Rotation);
    Position += _direction * _SPEED * (float)delta;

    _traveledDistance += _SPEED * delta;

    if (_traveledDistance > _RANGE)
    {
      _Destroy();
    }
  }

  private void _OnBodyEntered(Node2D body)
  {
    _Destroy();

    if (body is Damagable)
    {
      (body as Damagable).TakeDamage();
    }
  }

  private void _Destroy()
  {
    QueueFree();
  }

  public void Create()
  {

  }

  public void Shoot()
  {
    GD.Print("Shoot");
  }
}
