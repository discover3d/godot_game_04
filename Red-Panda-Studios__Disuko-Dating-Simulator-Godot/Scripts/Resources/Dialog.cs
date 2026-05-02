using Godot;

[GlobalClass]
public partial class Dialog : Resource
{ 
    [Export]
    public bool AutoAdvance { get; set; }

    //Data
    [Export]
    public string Text { get; set; }
    [Export]
    public string Actor { get; set; }
    [Export]
    public CharacterUpdate[] Characters { get; set; }
    [Export]
    public StoryEvent[] Event { get; set; }

    //Responses
    [Export]
    public Dialog[] Responses { get; set; }
    [Export]
    public bool IsResponse { get; set; }
    [Export]
    public string Branch { get; set; }
}
public enum Characters 
{
    Narrator = 0,
    Disuko = 1,
    Shiku = 2,
    Alien = 3,
}
public enum Emotions
{
    Happy = 0,
    Sad = 1,
    Disgust = 2,
    Anger = 3,
    Shocked = 4,
    Glock = 5,
    Smug = 6,
}
public enum Events
{
    Response = -500,
    PlayerName = -100,
    DeckSwap = -5,

    Empty = 0,

    PostEvent = 4000,
    //Endings
    Steven = 5000,
}
public enum Positions
{
    Left = 0,
    SlightLeft = 1,
    Center = 2,
    SlightRight = 3,
    Right = 4,
    OOB = 5,
}