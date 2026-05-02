using Godot;
using System;

[GlobalClass]
public partial class ResponseEvent : StoryEvent
{
    public override bool isPost
    {
        get { return true; }
    }

    public override void Start()
    {
        int CurrentPosition = DialogManager.Instance.CurrentPosition;
        CurrentPosition = DialogManager.Instance.currentScene.Scene.Length - 1;
        Dialog temp = DialogManager.Instance.currentScene.Scene[CurrentPosition];

        ResponseWizard.Instance.ClearOptions();

        foreach (Dialog diag in temp.Responses)
        {
            ResponseWizard.Instance.AddOption(diag.Text);
        }

        ResponseWizard.Instance.Show(DialogManager.Instance.OptionsRoot);
    }
    public override void Select(int index)
    {
        ResponseWizard.Instance.Hide(DialogManager.Instance.OptionsRoot);
        ScenePlay NextBranch = StoryManager.Instance.SetChapter(0).GetScenePlay(DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Responses[index].Branch, DialogManager.Instance.currentScene.SceneId);

        DialogManager.Instance.LoadDeck(NextBranch);
        InvokeComplete();
    }
}
