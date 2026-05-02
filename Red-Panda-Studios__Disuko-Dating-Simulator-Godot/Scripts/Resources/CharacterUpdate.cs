using Godot;
using System;

[GlobalClass]
public partial class CharacterUpdate : Resource
{
    [Export]
    public Characters Character { get; set; }

    [Export]
    public Positions Position { get; set; }

    [Export]
    public Emotions Emotion { get; set; }

    [Export]
    public bool isActive { get; set; } = true;
}
