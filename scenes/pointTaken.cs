using Godot;

public partial class pointTaken : Node
{
	private static int pointsTaken = 0;
	private void _GotThePoint(Node2D body) {
		if (body is flappybot)
		 { 
			pointsTaken += 1; 
			uiScore.scoreLabel.Text = "Score: " + pointsTaken; 
		 }
		
		switch (pointsTaken)
		{
			case < 19:
				Main.SetDifficulty(0);
				break;
			case < 39:
				Main.SetDifficulty(1);
				break;
			case < 69:
				Main.SetDifficulty(2);
				break;
			case < 90:
				Main.SetDifficulty(3);
				break;
			default:
				Main.SetDifficulty(4);
				break;
				
		}
	}

	public static void Reset() {
		pointsTaken = 0;
		uiScore.scoreLabel.Text = "Score: " + 0; 
	}

	public static int GetThePoints() {
		return pointsTaken;
	}
}
