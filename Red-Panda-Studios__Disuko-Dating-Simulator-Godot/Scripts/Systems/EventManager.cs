using Godot;
using Godot.Collections;

using System;

public partial class EventManager : Node2D
{
	public static EventManager Instance { get; private set; }
	private StoryEvent _StoryEvent { get; set; }
	public override void _Ready()
	{
		if (Instance != null) 
		{
			QueueFree();
			return;
		}
		Instance = this;
	}
	public void PulseSelect(int selection)
	{
		_StoryEvent.Select(selection);
	}

    public void PlayStoryEvent(StoryEvent Event)
    {
        if (Event == null) { return; }
        GD.Print("Playing Event...");
        _StoryEvent = Event;
        _StoryEvent.Start();
    }

    public override void _Process(double delta)
    {
		if (_StoryEvent != null) _StoryEvent.Update((float)delta);
    }
}
