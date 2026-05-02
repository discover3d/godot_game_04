using Godot;
using System;

[GlobalClass]
public partial class ScenePlay : Resource
{
    [Export]
    public Dialog[] Scene { get; set; }

    [Export]
    public string BranchId { get; set; }
    [Export]
    public string SceneId { get; set; }
}
