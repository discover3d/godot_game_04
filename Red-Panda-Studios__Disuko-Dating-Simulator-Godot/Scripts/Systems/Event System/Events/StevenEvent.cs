using Godot;
using System;
using DisukoDatingSimulator.Scripts.Systems;

[GlobalClass]
public partial class StevenEvent : StoryEvent
{
    [Export] private AudioStream _music;

    public override bool isPost
    {
        get { return true; }
    }

    public override void Start()
    {
        GD.Print("Ew steven...");
        AudioManager.Instance.PlayBGM(_music);

        //Do steven ending stuff here
        InvokeComplete();
    }
}
