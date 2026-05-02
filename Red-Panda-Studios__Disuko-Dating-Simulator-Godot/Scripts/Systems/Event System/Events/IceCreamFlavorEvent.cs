using Godot;
using System;

[GlobalClass]
public partial class IceCreamFlavorEvent : StoryEvent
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

        switch (index) 
        {
            case 0:
                GameStateManager.Instance.SetString("iceCreamFlavor", "Psytrance Pineapple");
                break;
            case 1:
                GameStateManager.Instance.SetString("iceCreamFlavor", "Rawstyle Raspberry");
                break;
            case 2:
                GameStateManager.Instance.SetString("iceCreamFlavor", "Drum n Banana");
                break;
            default:
                GameStateManager.Instance.SetString("iceCreamFlavor", "NULL");
                break;
        }

        DialogManager.Instance.LoadDeck(NextBranch);
        InvokeComplete();
    }
}
