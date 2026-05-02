using Godot;
using System;
using DisukoDatingSimulator.Scripts.Systems;

[GlobalClass]
public partial class MusicEvent : StoryEvent
{
    [Export] private AudioStream _music;
    public override void Start()
    {
        AudioManager.Instance.PlayBGM(_music);
        InvokeComplete();
    }
}
