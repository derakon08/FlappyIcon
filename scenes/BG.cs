using Godot;
using System;

public partial class BG : TextureRect
{
	private double scroll_speed = 0.1;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.Material._Set("shader_parameter/scroll_speed", scroll_speed);
	}
}
