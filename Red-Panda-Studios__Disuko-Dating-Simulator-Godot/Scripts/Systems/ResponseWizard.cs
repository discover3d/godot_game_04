using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class ResponseWizard : Node2D
{
	public static ResponseWizard Instance { get; private set; }

	private List<string> Options = new List<string>();

	public override void _Ready()
	{
		if (Instance != null) 
		{
			QueueFree();
			return;
		}

		Instance = this;
	}

	public ResponseWizard ClearOptions() 
	{
		Options.Clear();
		return this;
	}

	public ResponseWizard AddOption(string Option) 
	{
		Options.Add(Option);
		return this;
	}
	public ResponseWizard RemoveOption(int Option) 
	{
		Options.RemoveAt(Option);
		return this;
	}
	public ResponseWizard SetOptions(string[] options) 
	{
		Options = options.ToList();
		return this;
	}
	public ResponseWizard Show(Node parent) 
	{
		for (int i = 0; i < Options.Count; i++) 
		{
			var optionButton = GD.Load<PackedScene>("res://Nodes/OptionButton.tscn");
			var Ob = optionButton.Instantiate() as OptionButton;

			Ob.SetIndex(i);
			Ob.Text = Options[i];
			Ob.Position = new Vector2(0, (i * 75));

			//Instantiate and parent
			parent.AddChild(Ob);
		}

        return this;
    }
	public ResponseWizard Hide(Node parent)
	{
		foreach (Node child in parent.GetChildren()) 
		{ 
			child.QueueFree();
			parent.RemoveChild(child);
		}

        return this;
    }
}
