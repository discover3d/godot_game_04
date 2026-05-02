using Godot;
using System;
using System.Linq;

public partial class RenderTextState : DialogState
{
    private float TextTimer;
    private bool isRendered = false;

    public override void Update(float Delta)
    {
        if (TextTimer > DialogManager.Instance.TextSpeed && DialogManager.Instance.TextBox != null && !isRendered)
        {
            TextTimer = 0f;

            DialogManager.Instance.TextBox.VisibleCharacters++;
        }

        if (Input.IsActionJustPressed("Advance") && !isRendered)
        {
            DialogManager.Instance.TextBox.VisibleCharacters = DialogManager.Instance.TextBox.Text.Length;
            isRendered = true;
            return;
        }

        TextTimer += Delta;

        if (DialogManager.Instance.TextBox.VisibleCharacters >= DialogManager.Instance.TextBox.Text.Length)
        {
            isRendered = true;
        }

        if (isRendered && Input.IsActionJustPressed("Advance")) 
        {
            DialogManager.Instance.ChangeState(new PostTextEventState());
            return;
        }
    }
}
