using Godot;
using System;

public partial class uiScore : Control
{
	private static uiScore thisStatic;

	//timer
	public static int[] lastTime = new int[4] {0, 0, 0, 0};

	Label Label, Time, Hours;
	private double time;
	private bool toggleTimer = false, saveTime = true;
	private string timerDisplayed = "00:00:000", Miliseconds;
	private int Minutes, NLhours, Seconds;
	
	//score
	public static Label scoreLabel;

	public override void _Ready()
	{
		thisStatic = GetNode<uiScore>("./");
		scoreLabel = GetNode<Label>("Labeling/ScoreLabel");
		scoreLabel.Text = "Score: 0";

		//timer script
		Time = GetNode<Label>("Labeling/Time");
		Label = GetNode<Label>("Labeling/Label");
		Hours = GetNode<Label>("Labeling/Hours");
		
		Label.Text = "Time: ";
	}

	public override void _Process(double delta)
	{
		//timer
		if (toggleTimer)
		{
			time += delta;

			int indexOfMilisecs = time.ToString().IndexOf('.'); 
			Miliseconds = time.ToString().Substring(indexOfMilisecs + 1);
			Seconds = (int)time;

			if (Miliseconds.Length > 3)
		 	{
				Miliseconds = Miliseconds[..3];
			}
	
			if (Seconds >= 60)
		 	{
				time = 0;
				Minutes++;
		 	}
			if (Minutes >= 60)
		 	{
				Color color = new Color(1, 1, 0);
				Minutes = 0;
				NLhours += 1;
				Hours.Text = $"{NLhours}:";
				Hours.LabelSettings.FontColor = color;
		 	}
			timerDisplayed = string.Format("{0:00}:{1:00}:{2:00}", Minutes, Seconds, Miliseconds);
			Time.Text = timerDisplayed;
		}
		else if (saveTime)
		{
			int NLmiliseconds = Convert.ToInt32(Miliseconds);
			lastTime[0] = NLhours;
			lastTime[1] = Minutes;
			lastTime[2] = Seconds;
			lastTime[3] = NLmiliseconds;

			saveState.SaveGame();
			time = 0; NLhours = 0; Minutes = 0; Seconds = 0;
			saveTime = false;
		}
	}

	public static void resetDisplay()
	 {
		pointTaken.Reset();
		thisStatic.timerDisplayed = "00:00:000";
		thisStatic.Time.Text = thisStatic.timerDisplayed;
	 }
	
	public void ToggleThisTimer()
	 { 
		toggleTimer = !toggleTimer; 
		saveTime = true;
	 } 
}
