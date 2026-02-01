using Godot;
using Godot.Collections;

public partial class Pistol : Area2D
{
  private Marker2D _shootingPivot;
  private PackedScene _bullet;

  public override void _Ready()
  {
    _shootingPivot = GetNode<Marker2D>("PistolPivot/Sprite2D/ShootingPivot");

    _bullet = GD.Load<PackedScene>("res://scenes/bullet.tscn");
  }

  public override void _PhysicsProcess(double delta)
  {
    Array<Node2D> enemiesInRange = GetOverlappingBodies();

    if (enemiesInRange.Count > 0)
    {
      Node2D targetEnemy = enemiesInRange[0];
      LookAt(targetEnemy.GlobalPosition);
    }
  }

  private void _OnShootTimerTimeout()
  {
    _Shoot();
    GD.Print("SHOOT");
  }

  private void _Shoot()
  {
    var bulletInstance = _bullet.Instantiate<Bullet>();
    bulletInstance.GlobalPosition = _shootingPivot.GlobalPosition;
    bulletInstance.GlobalRotation = _shootingPivot.GlobalRotation;

    AddChild(bulletInstance);
  }
}
