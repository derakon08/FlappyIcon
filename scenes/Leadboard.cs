using Godot;

public partial class Leadboard : TextureRect
{
	//this all is aesthetic
	private TextureRect highScoreSprite;
	private double moveLabel = 0;
	private bool startTimer = true, moveBack = true;
	private Timer timer = new();

	//button stuff
	private Button closeTab;
	bool close = false;
	int speed = 0;

	//Tag management
	LineEdit tagEdit;
	int TagIndex = -1;
	
	public override void _Ready()
	{
		timer.OneShot = true;
		timer.WaitTime = 1;
		this.Visible = false;

		highScoreSprite = GetNode<TextureRect>("/root/Main/Menu/Leadboard/TextureRect");
		closeTab = GetNode<Button>("/root/Main/Menu/Leadboard/Button");
		tagEdit = GetNode<LineEdit>("./VBoxContainer/NameSignature/TextEdit");

		AddChild(timer);
		timer.Timeout += ToggleCloseTab;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (this.Position.Y < 700)
		 {
			
			this.Visible = true;
			CloseLeaderboard();
			MoveLabel();
			
			if (tagEdit.HasFocus() && TagIndex != -1){
				tagEdit.Editable = true;
				string newText = FormatText(tagEdit.Text, 3, out bool change);

				if (change) { 
					var Tag = GetNode<Label>("/root/Main/Menu/Leadboard/VBoxContainer/HighScore" + TagIndex + "/User");	
					tagEdit.Text = newText; 
					Tag.Text = newText;
					}
			}else{
				tagEdit.Editable = false;
			}

			if (startTimer)
			 {
				TagIndex = saveState.GetTagIndex();
				ShowScores();
				timer.Start();
				startTimer = false;
			 }
		 }
		else if (!startTimer || this.Visible)
		 {
			startTimer = true;
			this.Visible = false;
		 }
	}

	private string FormatText(string text, int maxValue, out bool changed){
		changed = false;
		if (text.Length > maxValue){
			changed = true;
			text = text[..maxValue];
		}
		
		for (int i = 0; i < text.Length; i++){
			if (char.IsLower(text[i])){
				changed = true; 
				text = text.ToUpper();
			 }
			}
		return text;
	}

	private void MoveLabel()
	 {
		if (moveLabel >= 1 || moveLabel <= -1)
		 { moveBack = !moveBack; }

		if (moveBack)
		 { moveLabel += 0.1; }
		else
		 { moveLabel -= 0.1; }

		Vector2 highScoreSpritePosition = highScoreSprite.Position;
		highScoreSpritePosition.Y += (float)moveLabel;
		highScoreSprite.Position = highScoreSpritePosition;
	 }

	private void CloseLeaderboard()
	 {
		if (closeTab.ButtonPressed) {
			if (TagIndex != -1) {saveState.SetTag(tagEdit.Text);}

			Control control = GetNode<Control>("/root/Main/Menu/Control");
			control.Show();
			ToggleCloseTab();
			close = true; 
		}

		if (close)
		 {
			speed += 5;
			this.Position += new Vector2(0, speed);
			
			if (this.Position.Y >  700)
			 { close = false; }
		 }
		else
		 {
			speed = 0; 
		 }
	 }
	
	private void ShowScores()
	 {
		var scores  = saveState.GetSaveState();
		for (int i = 0; i < scores.Item1.Length; i++)
		 {
			string nodeGetter = "/root/Main/Menu/Leadboard/VBoxContainer/HighScore" + i;
			Label points = GetNode<Label>(nodeGetter + "/Score");
			Label time = GetNode<Label>(nodeGetter + "/Time");
			Label tag = GetNode<Label>(nodeGetter + "/User");
			string timeScored;

			if (scores.Item2[i][0] != 0){timeScored = string.Format("{0:00}:{1:00}:{2:00}:{3:000}", scores.Item2[i][0], scores.Item2[i][1], scores.Item2[i][2], scores.Item2[i][3]);
			}else{timeScored = string.Format("{0:00}:{1:00}:{2:000}", scores.Item2[i][1], scores.Item2[i][2], scores.Item2[i][3]);}
			points.Text = scores.Item2[i][4].ToString();
			time.Text = timeScored;
			tag.Text = scores.Item1[i];
		 }
	 }


	 private void ToggleCloseTab()
	 {
		closeTab.Visible = !closeTab.Visible;
		closeTab.Disabled = !closeTab.Disabled;
	 }

	 private void _GrabFocusOnTag(){
		tagEdit.GrabFocus();
	 }
}
