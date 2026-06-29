using Godot;
using System;

public partial class Main : Node
{
	private PackedScene tempScene;
	private Timer timer;
	private static int difficulty = 0;
	private static PackedScene startAnimation;
	private static Main staticThis;

	public override void _Ready()
	{
		staticThis = GetNode<Main>("./");
		tempScene = GD.Load<PackedScene>("res://scenes/electricWall.tscn");
		startAnimation = GD.Load<PackedScene>("res://scenes/startAnimation.tscn");
		GD.Load("res://scenes/flappybot.cs");
		timer = GetNode<Timer>("./Timer");
		timer.Timeout += _OnTimeOut;
		
		this.CallDeferred("spawnBot", true);
	}

	private void _OnTimeOut()
	 {
		switch (difficulty)
		{
			case 0:
				timer.WaitTime = 3;
				electricWall.Speed = -5;
				break;
			case 1:
				timer.WaitTime = 2.3;
				electricWall.Speed = -6;
				break;
			case 2:
				timer.WaitTime = 2;
				electricWall.Speed = -7;
				break;
			case 3:
				timer.WaitTime -= timer.WaitTime < 1.4 ? 0 : 0.1;
				electricWall.Speed = timer.WaitTime < 1.4 ? -9 : -8;
				break;
			case 4:
				electricWall.Speed = -10;
				break;
		}

		var hazard = (Node2D)tempScene.Instantiate(); 
			AddChild(hazard); 
	}

	public static void spawnBot(bool isNPC = false) {
		if (isNPC == false)
		 { flappybot.alive = true; }
		
		Sprite2D sprite2D = (Sprite2D)startAnimation.Instantiate();
		staticThis.AddSibling(sprite2D);
	 }

	public static void SetDifficulty(int diff) {
		difficulty = diff;
		difficulty = Math.Clamp(difficulty, 0, 4);
	 }

	public static int ChangeDifficulty(int diff = 0) {
		difficulty += diff;
		difficulty = Math.Clamp(difficulty, 0, 4);

		return difficulty;
	 }

	public void _GameStart() {
		timer.WaitTime = 3;
		timer.Start();	
	 }

	public static void GameStop() {
		staticThis.timer.Stop();
	}


	public static void DisposeAssets()
	{
		foreach (Node disposable in staticThis.GetTree().GetNodesInGroup("disposable"))
		 { disposable.Free(); }
	}
}
