using Godot;
using System;
using DisukoDatingSimulator.Scripts;

public partial class BitFightersFighter : Node2D
{
    [Export] public BitFightersManager manager;

    [Export] public Sprite2D sprite;

    [Export] public Texture2D idleSprite;
    [Export] public Texture2D punchSprite;


    public override void _Ready()
    {
    }

    private void OnSpriteClicked()
    {
        if (manager.isPlaying)
        {
            manager.IncrementPlayerScore();
        }
    }

    public void Punch()
    {
        sprite.Texture = punchSprite;
    }
    
    public void Idle()
    {
        sprite.Texture = idleSprite;
    }
}
