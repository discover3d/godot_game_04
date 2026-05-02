using Godot;
using System;

[GlobalClass]
public partial class BitFightersEvent : StoryEvent
{
    private string BitPath = "res://Scenes/BitFighters.tscn";

    public override bool isPost
    {
        get { return true; }
    }

    public override void Start()
    {
        MiniGameManager.Instance.GetRoot().AddChild(GD.Load<PackedScene>(BitPath).Instantiate());
    }

    public override void Select(int sel)
    {
        DialogManager.Instance.LoadDeck(StoryManager.Instance.GetScenePlay(sel.ToString(), "3"));
        InvokeComplete();
    }
}
