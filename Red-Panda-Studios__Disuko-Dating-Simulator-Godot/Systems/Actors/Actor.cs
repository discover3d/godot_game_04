using Godot;
using System;

[GlobalClass]
public partial class Actor : Resource
{
    [Export]
    public Characters Character;

    [Export]
    public PackedScene Model { get; set; }

    [Export]
    public Vector3 DefaultRotation { get; set; }
}
