using Godot;

public partial class flappybot : CharacterBody2D
{	
	private const float JUMP_SPEED = -400;
	private float GRAVITY = 1000;	
	public static bool alive;
	private static bool Stunned = false;
	private Vector2 velocity;
	private AnimatedSprite2D icon;


	[Signal]
	 public delegate void NodeChangedEventHandler();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		alive = true;
		icon = GetNode<AnimatedSprite2D>("icon");
		EmitSignal("NodeChanged");
	}

	
	public override void _PhysicsProcess(double delta)
	{
		if (alive)
		{
			GRAVITY += GRAVITY < 2000 ? 2 : 0;
			
			if (Input.IsActionJustPressed("fly") && this.Position.Y > 55)
			{
				Stunned =  !(this.Position.Y < 630);
				GRAVITY = 1000;
				velocity.Y = JUMP_SPEED;
				icon.Play("flap"); 
			}
			else
			{
				Stunned =  !(this.Position.Y < 630 && this.Position.Y > 55);
				velocity.Y = this.Position.Y < 630 ? velocity.Y += (float)(GRAVITY * delta) : 0; 
			}

			if (Stunned)
			 { icon.Play("stunned"); }
			else if (icon.Animation == "flap" && icon.Frame == 2)
			{ icon.Play("fall"); }

			Position += velocity * (float)delta;
		}
		else
		{ 
			Main.GameStop();
			EmitSignal("NodeChanged");
			GD.Print("Over!");

			PackedScene finishAnimation = GD.Load<PackedScene>("res://scenes/finishAnimation.tscn");
			Node2D spriteAnimation = (Node2D)finishAnimation.Instantiate();
			spriteAnimation.Position = this.Position;

			AddSibling(spriteAnimation);
			QueueFree();
		}
	}
}
