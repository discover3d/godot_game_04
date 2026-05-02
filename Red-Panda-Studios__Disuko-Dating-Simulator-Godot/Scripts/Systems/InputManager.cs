using Godot;
using System;

public partial class InputManager : Node2D
{
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("Advance")) 
		{
			DialogManager.Instance.AdvanceText();
		}
	}
}
