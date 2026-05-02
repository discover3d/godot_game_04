using Godot;
using System;

public partial class DialogManager : Node2D
{
	public static DialogManager Instance { get; private set; }

	public ScenePlay currentScene { get; private set; }
	public int CurrentPosition { get; private set; }

	public bool RenderText { get; private set; }
	private float TextTimer;

	[Export]
	public float TextSpeed { get; set; }

	[Export]
	public RichTextLabel TextBox { get; private set; }

	[Export]
	public Control OptionsRoot { get; private set; }

    [Export]
    public Control FieldRoot { get; private set; }

    [Export]
    public LineEdit TextField { get; private set; }

    [Export]
    public RichTextLabel NameTag { get; private set; }

    private DialogState DialogState { get; set; }

    public override void _Ready()
	{
		if (Instance != null)
		{
			QueueFree();
			return;
		}
		Instance = this;
	}

	public override void _Process(double delta)
	{
		DialogState.Update((float)delta);
	}

	public void BindTextBox(RichTextLabel TextBox)
	{
		this.TextBox = TextBox;

		GD.Print("Bound Textbox: " + TextBox.Name);
	}
    public void BindNameTag(RichTextLabel NameTag)
    {
        this.NameTag = NameTag;

        GD.Print("Bound	NameTag: " + NameTag.Name);
    }
    public void BindOptionsRoot(Control OptionsNode)
    {
		OptionsRoot = OptionsNode;

        GD.Print("Bound Root: " + OptionsNode.Name);
    }

    public void BindFieldRoot(Control FieldNode)
    {
        FieldRoot = FieldNode;

        GD.Print("Bound Field: " + FieldNode.Name);
    }

    public void BindFieldText(LineEdit FieldNode)
    {
        TextField = FieldNode;

        GD.Print("Bound LineEdit: " + FieldNode.Name);
    }


    public void ResetPosition() 
	{
		CurrentPosition = 0;
	}
	public void IncrementPosition() 
	{
		CurrentPosition++;
	}
	public void SetPosition(int pos) 
	{
		CurrentPosition = pos;
	}


    public void AdvanceText()
	{
		DialogState.Advance();
	}

	public void SelectResponse(int index)
	{
		DialogState.Select(index);
	}

	public void EventComplete() 
	{
		DialogState.Complete();
	}

	public void HandleEvent(Events StoryEvent)
	{
        switch (StoryEvent)
        {
            case Events.PlayerName:
                throw new NotImplementedException();

            case Events.Steven:
				break;

            default:
                break;
        }
    }

	public string GetBranchId() => currentScene.BranchId;
	public int GetPosition() => CurrentPosition;

	public void LoadDeck(ScenePlay deck) 
	{
		currentScene = deck;
		CurrentPosition = 0;
	}

	public void ChangeState(DialogState state) 
	{
		GD.Print("STATE - " + state.GetType().Name);
		DialogState = state;
		DialogState.Start();
	}

	public void ShowInputField() 
	{
		FieldRoot.Show();
	}

	public void HideInputField() 
	{
		FieldRoot.Hide();
	}

	public string GetText() => TextField.Text;
} 

