using Godot;
using Godot.Collections;

public partial class Pistol : Area2D
{
  public override void _PhysicsProcess(double delta)
  {
    Array<Node2D> enemiesInRange = GetOverlappingBodies();

    if (enemiesInRange.Count > 0)
    {
      Node2D targetEnemy = enemiesInRange[0];
      LookAt(targetEnemy.GlobalPosition);
    }
  }
}
