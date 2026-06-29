using Godot;

public partial class finishAnimation : Node2D
{
	private float SpeedX = -1;
	private float SpeedY = -6;
	Control menu;
	private bool oneTimer= true;

	// Called when the noVe enters the scene tree for the first time.
	public override void _Ready()
	{
		menu = GetNode<Control>("/root/Main/Menu");
		 
		GetNode<CpuParticles2D>("CPUParticles2D").Emitting = true;
		GetNode<CpuParticles2D>("CPUParticles2D2").Emitting = true;
		GetNode<CpuParticles2D>("CPUParticles2D3").Emitting = true;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (SpeedX > -7)
		 { SpeedX -= (float) 0.01; } 
		if (SpeedY < 10)
		 { SpeedY += (float) 0.3; }
		this.Position += new Vector2(SpeedX, SpeedY);

		if (this.Position.Y > 1000)
		 {
			if (oneTimer)
			{
				Main.spawnBot(true); 
				menu.Show(); 
				oneTimer = false;
			}
		 }
		if (this.Position.Y > 2000)
		 {
			QueueFree(); 
		 }
	}
}
