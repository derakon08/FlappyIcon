using Godot;
using System;

public partial class autoflappydiff : Control
{
	private Label label;

	public override void _Ready()
	{ label = GetNode<Label>("./Label"); }

	private void _AddingPressed()
	{ label.Text = Main.ChangeDifficulty(1).ToString(); }

	private void _SubtractPressed()
	{ label.Text = Main.ChangeDifficulty(-1).ToString(); }
}
