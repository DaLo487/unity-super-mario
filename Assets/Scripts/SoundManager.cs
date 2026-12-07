using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public AudioClip death;
    public AudioClip levelComplete;
    public AudioClip starman;
    public AudioClip timeUp;
    public AudioClip coin;
    public AudioClip jump;
    public AudioClip bigJump;
    public AudioClip brickSmash;
    public AudioClip powerUpAppear;
    public AudioClip shrink;
    public AudioClip pipe;

    private AudioSource source;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        source = GetComponent<AudioSource>();
    }

    private static void Play(AudioClip clip)
    {
        if (Instance != null && Instance.source != null && clip != null)
        {
            Instance.source.PlayOneShot(clip);
        }
    }

    public static void PlayDeath() { if (Instance != null) Play(Instance.death); }
    public static void PlayLevelComplete() { if (Instance != null) Play(Instance.levelComplete); }
    public static void PlayStarman() { if (Instance != null) Play(Instance.starman); }
    public static void PlayTimeUp() { if (Instance != null) Play(Instance.timeUp); }
    public static void PlayCoin() { if (Instance != null) Play(Instance.coin); }
    public static void PlayJump() { if (Instance != null) Play(Instance.jump); }
    public static void PlayBigJump() { if (Instance != null) Play(Instance.bigJump); }
    public static void PlayBrickSmash() { if (Instance != null) Play(Instance.brickSmash); }
    public static void PlayPowerUpAppear() { if (Instance != null) Play(Instance.powerUpAppear); }
    public static void PlayShrink() { if (Instance != null) Play(Instance.shrink); }
    public static void PlayPipe() { if (Instance != null) Play(Instance.pipe); }
}