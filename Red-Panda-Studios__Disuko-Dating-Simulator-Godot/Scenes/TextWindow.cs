using Godot;
using System;

public partial class TextWindow : Node2D
{
	[Export]
	public RichTextLabel TextBox;

    [Export]
    public RichTextLabel NameTag;

    [Export]
	public Control OptionsRoot;

    [Export]
    public Control FieldRoot;

    [Export]
    public LineEdit FieldText;

    [Export]
    public ScenePlay Deck;

    [Export]
    public Node2D MGRoot;

	[Export]
	public Node CharacterRoot;

    public override void _Ready()
	{
		if(DialogManager.Instance == null) {
			QueueFree();
			return;
		}

		DialogManager.Instance.BindTextBox(TextBox);
		DialogManager.Instance.BindNameTag(NameTag);

		DialogManager.Instance.BindOptionsRoot(OptionsRoot);

		DialogManager.Instance.BindFieldRoot(FieldRoot);
		DialogManager.Instance.BindFieldText(FieldText);

		ActorManager.Instance.BindCharacterRoot(CharacterRoot);

		MiniGameManager.Instance.BindMiniGameRoot(MGRoot);

		DialogManager.Instance.LoadDeck(Deck);


		DialogManager.Instance.ChangeState(new LoadTextState());
    }
}
