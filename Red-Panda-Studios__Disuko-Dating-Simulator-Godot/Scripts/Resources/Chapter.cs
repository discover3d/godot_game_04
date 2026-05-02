using Godot;
using System;

[GlobalClass]
public partial class Chapter : Resource
{
    [Export]
    public string Path { get; set; }
    [Export]
    public string Name { get; set; }
    [Export]
    public string UID { get; set; }
}
