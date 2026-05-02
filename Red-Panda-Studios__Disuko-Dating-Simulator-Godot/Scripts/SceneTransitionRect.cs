using Godot;
using System;

public partial class SceneTransitionRect : ColorRect
{

	[Export] public string nextScenePath;

	private AnimationPlayer animPlayer;

	private string currentAnim;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		string animPath = "Canvas/SceneTransitionRect/AnimationPlayer";
		animPlayer = GetTree().Root.GetChild(0).GetNode<AnimationPlayer>(animPath);

		currentAnim = "FadeFromWhite";
		animPlayer.Play(currentAnim);

	}

	public void TransitionScene()
	{
		currentAnim = "FadeToWhite";
		animPlayer.Play(currentAnim);
	}

	public void AnimationFinished(StringName name)
	{
		if (currentAnim == "FadeToWhite")
		{
			GetTree().ChangeSceneToFile(nextScenePath);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	
}
