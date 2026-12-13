using Godot;
using System;

public partial class Inventory : Node
{
	public static Inventory PlayerInventoryGlobal;
	
	public int BonesCounter;
	public int BrokenBonesCounter;
	public int CaterpillerCounter;
	public int WoolCounter;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PlayerInventoryGlobal = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionPressed("inventory"))
		{
			GetTree().Paused = true;
			GetNode<Panel>("Inventory Panel").Show();
		}
	}

	public void _on_button_pressed()
	{
		GetNode<Panel>("Inventory Panel").Hide();
		GetTree().Paused = false;
	}
}
