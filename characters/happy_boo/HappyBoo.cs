using Godot;

public partial class HappyBoo : Node2D
{
  private AnimationPlayer _animationPlayer;

  public override void _Ready()
  {
    _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
  }

  public void PlayIdleAnimation()
  {
    _animationPlayer.Play("idle");
  }

  public void PlayWalkAnimation()
  {
    _animationPlayer.Play("walk");
  }
}
