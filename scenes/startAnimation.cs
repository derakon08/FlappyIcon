using Godot;
using System;

public partial class startAnimation : Sprite2D
{
	private flappybot player;
	private autoflapper autoflappy;
	private Control uiScore;

	public override void _Ready()
	{
		uiScore timerBox = GetNode<uiScore>("/root/Main/uiScore");
		uiScore = GetNode<Control>("/root/Main/uiScore");
		this.Position = new Vector2(-5, 300);

		if (flappybot.alive == false)
		{
			PackedScene autoflappy = GD.Load<PackedScene>("res://scenes/autoflapper.tscn");
			this.autoflappy = (autoflapper)autoflappy.Instantiate();
		}
		else
		{
			PackedScene playerScene = GD.Load<PackedScene>("res://scenes/flappybot.tscn");
			player = (flappybot)playerScene.Instantiate();
			player.NodeChanged += timerBox.ToggleThisTimer;
		}

		Main.DisposeAssets();
		this.TreeExiting += GetNode<Main>("/root/Main")._GameStart;
	}

	
	public override void _Process(double delta)
	{
		if (this.Position.X < 360)
		{
			this.Position += new Vector2(5, 0);
		}
		else
		{
			if (flappybot.alive == false)
			 { 
				Main.SetDifficulty(1);
				autoflappy.Position = this.Position;
				AddSibling(autoflappy); 
			 }
			else
			 { 
				Main.SetDifficulty(0);
				uiScore.Visible = true;

				player.Position = this.Position;
				flappybot.alive = true;
				AddSibling(player);
			 }		
			QueueFree();
		}
	}
}
