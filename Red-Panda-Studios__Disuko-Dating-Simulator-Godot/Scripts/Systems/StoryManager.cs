using Godot;

using System;

[GlobalClass]
public partial class StoryManager : Node2D
{
    public static StoryManager Instance { get; private set; }

    [Export]
    public Chapter[] Chapters;

    private int CurrentChapter;

    public override void _Ready()
    {
        if (Instance != null)
        {
            QueueFree();
            return;
        }
        Instance = this;
    }

    public StoryManager SetChapter(int index)
    {
        CurrentChapter = index;
        return this;
    }
    public ScenePlay GetScenePlay(string Branch, string Scene)
    {
        return GD.Load<ScenePlay>(Chapters[CurrentChapter].Path + "c" + Chapters[CurrentChapter].UID + "_s" + Scene + "_b" + Branch + ".tres");
    }
}