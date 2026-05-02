using System;
using System.Threading.Tasks;
using Godot;

public partial class BitFightersManager : Node
{    
    private int playerScore;
    private int _shikuScore;

    private float ShikuCooldown;

    public bool isPlaying { get; private set; }


    [Export]
    public float Cooldown;

    [Export] private BitFightersFighter _fighter;
    [Export] private Timer _gameTimer;

    [Export] private RichTextLabel _playerScoreText;
    [Export] private RichTextLabel _shikuScoreText;
    [Export] private RichTextLabel _timerText;

    public override void _Ready()
    {
        InitGame();
    }

    public void InitGame()
    {
        playerScore = 0;
        _shikuScore = 0;

        isPlaying = true;
        _gameTimer.Start();
    }

    public override void _Process(double delta)
    {
        if (_gameTimer.TimeLeft <= 0) 
        {
            return;
        }

        ShikuCooldown -= (float)delta;

        if (ShikuCooldown <= 0f && GD.RandRange(0, 10) == 0) 
        {
            _shikuScore++;

            ShikuCooldown = Cooldown;
        }

        UpdateScoreBoard();
    }

    public void IncrementPlayerScore() 
    {
        playerScore++;
    }

    public void UpdateScoreBoard()
    {
        _timerText.Text = "[center]" + ((int)_gameTimer.TimeLeft).ToString() + "[/center]";
        _playerScoreText.Text = "[center]" + playerScore.ToString() + "[/center]";
        _shikuScoreText.Text = "[center]" + _shikuScore.ToString() + "[/center]";
    }
  
    public void GameEnd()
    {
        isPlaying = false;

        if (playerScore > _shikuScore)
        {
            GD.Print("Player Won!");

            DialogManager.Instance.SelectResponse(2);
        }
        else
        {
            GD.Print("Shiku Won...");

            DialogManager.Instance.SelectResponse(1);
        }

        QueueFree();
    }
}