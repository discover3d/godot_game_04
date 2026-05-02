using DisukoDatingSimulator.Scripts.Systems;

using Godot;
using System;

[GlobalClass]
public partial class VariableMusicWithIntroEvent : StoryEvent
{
    [Export]
    public bool PostEvent { get; set; }

    [Export]
    public string StoryVariable { get; set; }

    [Export]
    public AudioCondition[] Conditions;

    public override bool isPost => PostEvent;

    public override void Start()
    {
        if (GameStateManager.Instance == null || AudioManager.Instance == null) 
        {
            GD.Print("Game State Manager or Audio Manager is NULL");
            InvokeComplete();
            return;
        }

        string Output = string.Empty;

        try 
        {
            Output = (string)GameStateManager.Instance.GetValue(StoryVariable);
        }
        catch (Exception ex) 
        {
            GD.PrintErr(ex.Message);
            InvokeComplete();
            return;
        }

        //it sure is hot in here, let's turn on the ac
        foreach (AudioCondition AC in Conditions) 
        {
            if (AC.StoryVariable == Output) 
            {
                AudioManager.Instance.PlayBGMWithIntro(AC.Intro, AC.Loop);
                break;
            }
        }

        InvokeComplete();
    }
}

