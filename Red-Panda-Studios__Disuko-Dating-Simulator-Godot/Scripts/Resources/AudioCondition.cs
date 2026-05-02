using Godot;
using System;

[GlobalClass]
public partial class AudioCondition : Resource
{
    [Export]
    public string StoryVariable { get; set; }

    [Export]
    public AudioStream Intro;

    [Export]
    public AudioStream Loop;
}
