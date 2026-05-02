using Godot;
using System;

[GlobalClass]
public partial class OptionButton : Button
{
    private int index;

    public void OnClick() 
    {
        if (DialogManager.Instance == null) 
        {
            return;
        }

        DialogManager.Instance.SelectResponse(index);
    }

    public void SetIndex(int index) 
    {
        this.index = index;
    }
}
