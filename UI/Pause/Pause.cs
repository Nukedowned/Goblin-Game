using Godot;
using System;

public partial class Pause : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionPressed("pause_menu"))
		{
			GetTree().Paused = true;
			GetNode<Panel>("Pause Panel").Show();
		}
	}

	public void _on_resume_pressed()
	{
		GetNode<Panel>("Pause Panel").Hide();
		GetTree().Paused = false;
	}
}