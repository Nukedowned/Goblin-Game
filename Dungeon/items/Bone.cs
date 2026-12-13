using Godot;
using System;

public partial class Bone : Node2D
{ 
	
	public void _on_area_2d_body_entered(Node body)
	{
		if (body.Name == "Goblin")
		{
			QueueFree();
		}
	}
}
