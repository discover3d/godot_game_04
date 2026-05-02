using Godot;
using System;

public partial class LoadTextState : DialogState
{
    public override void Start()
    {
        if (DialogManager.Instance.TextBox == null)
        {
            GD.PrintErr("Text box is null!");
            return;
        }

        int CurrentPosition = DialogManager.Instance.CurrentPosition;

        Dialog dialog = DialogManager.Instance.currentScene.Scene[CurrentPosition];

        GD.Print(dialog.Branch);

        foreach (CharacterUpdate cu in dialog.Characters) 
        {
            ActorManager.Instance.CharacterUpdate(cu);
        }

        if (dialog.Text.Contains("[NAME]"))
        {
            dialog.Text = dialog.Text.Replace("[NAME]", (string)GameStateManager.Instance.GetValue("playerName"));
        }

        if (dialog.Text.Contains("[ICE CREAM FLAVOR]"))
        {
            dialog.Text = dialog.Text.Replace("[ICE CREAM FLAVOR]", (string)GameStateManager.Instance.GetValue("iceCreamFlavor"));
        }

        DialogManager.Instance.TextBox.Text = dialog.Text;

        DialogManager.Instance.NameTag.Text = $"[center]{dialog.Actor}[/center]";

        DialogManager.Instance.TextBox.VisibleCharacters = 0;

        //EventManager.Instance.SetEvent(DialogManager.Instance.currentScene.Scene[CurrentPosition].Event);

        DialogManager.Instance.ChangeState(new PreTextEventState());
    }
}
