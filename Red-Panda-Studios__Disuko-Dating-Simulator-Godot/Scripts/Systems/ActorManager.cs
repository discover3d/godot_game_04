using Godot;
using System;
using System.Collections.Generic;

public partial class ActorManager : Node
{
    public static ActorManager Instance { get; private set; }

    [Export]
    public Actor[] Actors;

    [Export]
    public string ActorDisplayPath;

    private List<ActingCharacter> ActingCharacters = new List<ActingCharacter>();

    private Node CharacterRoot;

    [Export]
    public float[] Positions;

    [Export]
    public Actor DefaultMesh;


    public override void _Ready()
    {
        if (Instance != null) 
        {
            QueueFree();
            return;
        }
        Instance = this;
    }

    public void BindCharacterRoot(Node Root) 
    {
        CharacterRoot = Root;
        GD.Print("Bound Character Root: " + Root.Name);
    }

    public void CharacterUpdate(CharacterUpdate chara) 
    {
        if (CharacterRoot == null) 
        {
            GD.Print("Character Root is NULL!");
            return;
        }

        ActingCharacter currentUpdate = null;

        foreach (var character in ActingCharacters) 
        {
            if (character.Controller._Actor.Character == chara.Character) 
            {
                currentUpdate = character;
                GD.Print("Found Character!");
            }
        }

        if (currentUpdate == null) 
        {
            GD.Print("Generating new character");
            //Make a new character portrait
            Sprite2D Character = new Sprite2D();

            //Add it to the node with the others
            CharacterRoot.AddChild(Character);

            //This is just to hold the data, prob can be reduced later lol
            ActingCharacter ac = new ActingCharacter();
            ac.Position = global::Positions.OOB;

            //Make the controller for the character (is a subviewport)
            ActorController controller = GD.Load<PackedScene>(ActorDisplayPath).Instantiate() as ActorController;

            //Get the actor mesh
            controller._Actor = FindCharacter(chara.Character);

            if (controller._Actor == null) 
            {
                controller._Actor = DefaultMesh;
            }

            ac.Controller = controller;
            ac.Render = Character;

            //Add the controller as a child of the character
            Character.AddChild(controller);

            //Finally change some values
            Character.Scale = new Vector2(0.4f, 0.4f);
            Character.Texture = controller.GetTexture();

            float xAnchor = 0f;

            //Calculate x-pos based on nearest anchor
            if (chara.Position != 0) 
            {
                //cursed line cursed line cursed line
                xAnchor = chara.Position - 2 < 0 ? -1000f : 1000f;
            }

            Character.Position += new Vector2(xAnchor, 110);

            ActingCharacters.Add(ac);
            currentUpdate = ac;

            //Character can now be animated
        }

        if (!chara.isActive) 
        {
            ActingCharacters.Remove(currentUpdate);

            currentUpdate.Render.Free();
            return;
        }

        if (currentUpdate.CurrentTween != null && currentUpdate.CurrentTween.IsRunning())
        {
            currentUpdate.CurrentTween.Kill();
            GD.Print(currentUpdate.Position);
            currentUpdate.Render.Position = new Vector2(Positions[(int)currentUpdate.Position], 110f);
            currentUpdate.Controller.UpdateRotation(currentUpdate.Render.Position.X - Positions[0] / Positions[Positions.Length - 1] - Positions[0]);
            currentUpdate.CurrentTween = null;
        }

        int fixedIndex = (int)chara.Position;

        //In some instances we might reach a value of 6, the highest we should ever be able to reach is 5. what god have I angered.
        if (fixedIndex >= Positions.Length) 
        {
            GD.Print("Fix index");
            fixedIndex = Positions.Length - 1;
        }

        float frozenX = currentUpdate.Render.Position.X;


        if (currentUpdate.Position != chara.Position)
        {
            GD.Print(fixedIndex);
            //Turn the character
            Tween tween = CreateTween();

            tween.TweenMethod(Callable.From((float f) =>
            {
                currentUpdate.Render.Texture = currentUpdate.Controller.GetTexture();
                currentUpdate.Render.Position = new Vector2(Mathf.Lerp(frozenX, Positions[fixedIndex], f), 110f);
                currentUpdate.Controller.UpdateRotation((currentUpdate.Render.Position.X - Positions[0]) / (Positions[Positions.Length - 1] - Positions[0]));
            }), 0f, 1f, 0.25);

            currentUpdate.CurrentTween = tween;
        }

        currentUpdate.Position = chara.Position;
        currentUpdate.Controller.PlayIdle();
    }

    private Actor FindCharacter(Characters chara) 
    {
        foreach (var actor in Actors) 
        {
            if(actor.Character == chara) return actor;
        }
        return null;
    }
}

public class ActingCharacter 
{ 
    public ActorController Controller { get; set; }
    public Sprite2D Render { get; set; }
    public Positions Position { get; set; }
    public Tween CurrentTween { get; set; }
}
