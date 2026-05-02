using Godot;
using System;

[GlobalClass]
public partial class SceneSwapEvent : StoryEvent
{
    [Export]
    public int SceneId;

    public override bool isPost
    {
        get { return true; }
    }

    public override void Start()
    {
        ScenePlay scene = StoryManager.Instance.GetScenePlay("0", SceneId.ToString());

        DialogManager.Instance.LoadDeck(scene);
        InvokeComplete();
    }
}
