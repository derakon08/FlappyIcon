using Godot;
using System;

public partial class WorldEnds2 : Area2D
{
	private bool teleport = false;
	flappybot body;

	public override void _Process(double delta)
	{
		if (teleport)
			body.Position = new Vector2(body.Position.X, this.Position.Y - 20); 
	}

	private void _on_body_entered(Node2D body){
		if (body is flappybot)
		 {
			teleport = true;
			this.body = (flappybot)body;
		 }
	}

	private void _on_body_exited(Node2D body) {
		if (body is flappybot)
		 teleport = false;
	}
}
