using Godot;
using System;

public partial class electricWall : Node2D
{
	public static double Speed = -5;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var spawnHeight = new Random();
		this.Position = new Vector2(1300, spawnHeight.Next(-120, 190));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{	
		this.Position += new Vector2((float)Speed, 0);
		if (this.Position.X < -90) Free(); 		 
	}
	
	private void _on_body_entered(Node2D body)
	{
		if (body is flappybot)
		 { 
			flappybot.alive = false; 
			electricWall.Speed = 0;
		 }
	}
}
