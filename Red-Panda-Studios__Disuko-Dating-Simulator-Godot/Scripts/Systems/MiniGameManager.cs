using Godot;
using System;

public partial class MiniGameManager : Node
{
	public static MiniGameManager Instance { get; private set; }

	[Export]
	public Node2D MiniGameRoot { get; private set; }

	public override void _Ready()
	{
		if (Instance != null) 
		{
			QueueFree();
			return;
		}
		Instance = this;
	}

	public void BindMiniGameRoot(Node2D Root) 
	{
		MiniGameRoot = Root;

		GD.Print("Bound MG Root: " + Root.Name);
	}

	public Node2D GetRoot() 
	{
		return MiniGameRoot;
	}
}
