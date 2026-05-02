using Godot;
using System;
using DisukoDatingSimulator.Scripts.Systems;

[GlobalClass]
public partial class SFXEvent : StoryEvent
{
    [Export] private AudioStream _sfx;
    public override void Start()
    {
        AudioManager.Instance.PlaySound(_sfx);
        InvokeComplete();
    }
}
