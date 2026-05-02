using Godot;
using System;

[GlobalClass]
public partial class PlayerNameEvent : StoryEvent
{
    public override bool isPost
    {
        get { return true; }
    }

    public override void Start()
    {
        //Show Field
        DialogManager.Instance.ShowInputField();
    }

    public override void Select(int sel)
    {
        DialogManager.Instance.HideInputField();

        if (DialogManager.Instance.GetText().ToLower().Trim() == "steven") 
        {
            ScenePlay Steven = StoryManager.Instance.SetChapter(0).GetScenePlay(DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Responses[1].Branch, DialogManager.Instance.currentScene.SceneId);

            DialogManager.Instance.LoadDeck(Steven);

            InvokeComplete();
            return;
        }

        ScenePlay NotSteven = StoryManager.Instance.SetChapter(0).GetScenePlay(DialogManager.Instance.currentScene.Scene[DialogManager.Instance.CurrentPosition].Responses[0].Branch, DialogManager.Instance.currentScene.SceneId);
        GameStateManager.Instance.SetString("playerName", DialogManager.Instance.GetText());

        DialogManager.Instance.LoadDeck(NotSteven);
        InvokeComplete();
    }
}
