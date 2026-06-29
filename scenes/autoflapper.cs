using Godot;
using System;

public partial class autoflapper : Node2D
{
	private const float JUMP_SPEED = -400;
	private float GRAVITY = 1000;
	private Timer Cooldown;
	private Vector2 Velocity;
	private bool Flap = false;

	public override void _Ready()
	{
		Cooldown = GetNode<Timer>("./Cooldown");
		Cooldown.OneShot = true;
		Cooldown.WaitTime = 0.10;
	}

	public override void _Process(double delta)
	{
		if ((Flap && Cooldown.TimeLeft <= 0) || this.Position.Y > 550)
		 {
			Cooldown.WaitTime = 0.15;
			Cooldown.Start();
			Velocity.Y = JUMP_SPEED;
		 }
		else
		 { Velocity.Y += (float)(GRAVITY * delta); }

		this.Position += Velocity * (float)delta;

	}

	private void _WallDetectorEntered(Area2D area)
	{
		Flap = true; 
	}


	private void _WallDetectorExited(Area2D area)
	{
		Flap = false; 
	}
}
