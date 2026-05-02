using Godot;
using System;

public partial class DateButton : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void TransitionScene()
	{
		GetTree().ChangeSceneToFile("res://Scenes/game_scene.tscn");
	}
}
