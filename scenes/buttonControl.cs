using Godot;
using System;

public partial class buttonControl : Control
{
	private Control menu;
	private Node mainNode;

	//start button stuff//
	Button startButton;
	public int changeSceneCountdown = 2;
	private bool startGame = false;
	private Random random = new();
	private double time = 0;
	private Color color;
	
	//arcade button stuff//
	TextureRect leaderBoard;
	Button ArcadeButton;
	bool toggleLeaderBoard = false;

	public override void _Ready()
	{
		mainNode = GetNode<Node>("/root/Main");
		menu = (Control)this.GetParent();

		//start button stuff//
		startButton = GetNode<Button>("./StartButton");
		startButton.Text = "Press to start!";
		color = (Color)startButton.Get("theme_override_colors/font_color"); 
		
		//arcade button stuff//
		ArcadeButton = GetNode<Button>("./ArcadeButton");
		leaderBoard = GetNode<TextureRect>("/root/Main/Menu/Leadboard");
	}

	public override void _Process(double delta)
	{
		ArcadeButtonFunction();
		StartButtonFunction(delta);
	}
	
	private void StartButtonFunction(double delta)
	 {
		if (startGame)
		 {
			
			float a, b, c;
			
			time += delta;
			if (time > 0.6)
			 {
				changeSceneCountdown--;
				time = 0;

				a=(float)random.NextDouble(); 
				b=(float)random.NextDouble();
				c=(float)random.NextDouble();

				Color randomColor = new(a, b, c);
				startButton.Set("theme_override_colors/font_disabled_color", randomColor);
				startButton.Set("theme_override_colors/font_hover_color", randomColor);
			 }
			
			if (changeSceneCountdown <= 0)
			 {
				Main.GameStop();
				menu.Hide();
				uiScore.resetDisplay();
				
				changeSceneCountdown = 2;
				startButton.Text = "Try again?";
				startGame = false;
				Main.spawnBot();
			 }
		 }
		else
		 { 
			startButton.Disabled = !startButton.Visible; 
			ArcadeButton.Disabled = !ArcadeButton.Visible;
		 }

		if (startButton.ButtonPressed)
		 { 
			startButton.Disabled = true;
			ArcadeButton.Disabled = true;
			flappybot.alive = false;
			startGame = true; 
		 }
	 }
	
	private void ArcadeButtonFunction()
	 {
		
		if (ArcadeButton.ButtonPressed)
		 { 
			this.Hide();
			leaderBoard.Show();
			toggleLeaderBoard = true; 
		 }

		if (toggleLeaderBoard)
		 {
			int speed = leaderBoard.Position.Y < 160 ? 10 : 30;
			leaderBoard.Position -= new Vector2(0, speed);
			if (leaderBoard.Position.Y < 110)
			 { toggleLeaderBoard = false; }
		 }
		else
		 {
			if (leaderBoard.Position.Y < 160)
			 { leaderBoard.Position += new Vector2(0, 7); }
		 }
	 }
}
