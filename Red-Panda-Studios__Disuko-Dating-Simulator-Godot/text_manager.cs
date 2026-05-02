using Godot;
using System;

public partial class text_manager : Node2D
{
	public static text_manager instance;

	[Export]
	public string LabelPath;

	RichTextLabel TextWindow;

	[Export]
	public float TextInteraval = 0.05f;

	bool textReady;
	float Sleep = 0f;

    public override void _Ready()
	{
		if (instance != null) 
		{
			QueueFree();
			return;
		}

		instance = this;
		TextWindow = GetTree().Root.GetChild(0).GetNode<RichTextLabel>(LabelPath);

        GD.Print(TextWindow == null ? "Text Window is NULL!" : "Text window was found");
	}

    public override void _Process(double delta)
    {
		if (TextWindow == null) return;

		Sleep += (float)delta;

        if (!textReady && Sleep > TextInteraval)
        {
			TextWindow.VisibleCharacters++;
			Sleep = 0f;
        }

		if (TextWindow.VisibleCharacters == TextWindow.Text.Length) 
		{
            textReady = true;
		}

        base._Process(delta);
    }

    public void ShowString(string line) 
	{
		if (line == string.Empty || line == null) 
		{
			GD.PrintErr("Line is empty!");
			return;
		}

        textReady = false;
		TextWindow.Text = line;
		Sleep = 0f;
	}
}
