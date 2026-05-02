using Godot;

namespace DisukoDatingSimulator.Scripts.Systems;

public partial class AudioManager : Node
{
    public static AudioManager Instance  { get; private set; }
    
    [Export]private AudioStreamPlayer _sfxPlayer;
    [Export]private AudioStreamPlayer _bgmPlayer;
    
    private AudioStream _introStream;
    private AudioStream _loopStream;

    public override void _Ready()
    {
        if (Instance != null)
        {
            QueueFree();
            return;
        }
        Instance = this;
    }

    public void PlayBGM(AudioStream bgm)
    {        
        _bgmPlayer.Stream = bgm;
        _bgmPlayer.Play();
    }
    
    public void PlayBGMWithIntro(AudioStream intro, AudioStream loop)
    {
        _loopStream = loop;
        _introStream = intro;
        _bgmPlayer.Stream = _introStream;
        _bgmPlayer.Play();
    }

    private void OnIntroFinished()
    {
        _bgmPlayer.Stream = _loopStream;
        _bgmPlayer.Play();
    }

    public void PlaySound(AudioStream sound)
    {
        _sfxPlayer.Stream = sound;
        _sfxPlayer.Play();
    }
    
    
}