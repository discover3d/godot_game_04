using Godot;
using System;

public partial class ActorController : SubViewport
{
    [Export]
    public Actor _Actor { get; set; }

    [Export]
    public Node3D CharacterAnchor { get; set; }

    [Export]
    public Animation idle;


    public override void _Ready()
    {
        Node3D Actor = _Actor.Model.Instantiate() as Node3D;
        Actor.RotationDegrees = _Actor.DefaultRotation;

        CharacterAnchor.AddChild(Actor);
    }

    //Update the rotation of the actor based on t (a value between 0 and 1)
    public void UpdateRotation(float t)
    {
        //t = t + (t * 0.1f);

        float FixedT = Mathf.Clamp(t, 0f, 1f);
        float RotY = FixedT * -90f + _Actor.DefaultRotation.Y;

        var CharaRot = CharacterAnchor.RotationDegrees;
        CharaRot.Y = RotY;

        CharacterAnchor.RotationDegrees = CharaRot;
    }

    public void PlayIdle() 
    {
        AnimationPlayer anim = CharacterAnchor.GetNode("Root Scene/AnimationPlayer") as AnimationPlayer;
        if (!anim.HasAnimation("DDS/Idle")) {
            AnimationLibrary animationLibrary = new AnimationLibrary();
            animationLibrary.AddAnimation("Idle", idle);
            anim.AddAnimationLibrary("DDS", animationLibrary);
        }
        anim.Play("DDS/Idle");
    }
}
