using Godot;
using System;
using DisukoDatingSimulator.Scripts.Systems;

[GlobalClass]
public partial class MusicWithIntroEvent : StoryEvent
{
    [Export] private AudioStream _musicIntro;
    [Export] private AudioStream _musicLoop;

    public override void Start()
    {
        AudioManager.Instance.PlayBGMWithIntro(_musicIntro, _musicLoop);
        InvokeComplete();
    }
}
