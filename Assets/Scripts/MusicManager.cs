using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [System.Serializable]
    public struct LevelTrack
    {
        public string sceneName; // 例如 "1-1"
        public AudioClip clip;
    }

    public LevelTrack[] tracks;

    private AudioSource source;
    private string currentScene;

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

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayForScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayForScene(scene.name);
    }

    private void PlayForScene(string sceneName)
    {
        AudioClip clip = null;
        foreach (LevelTrack track in tracks)
        {
            if (track.sceneName == sceneName)
            {
                clip = track.clip;
                break;
            }
        }

            if (clip != null)
            {
                source.clip = clip;
                source.loop = true;
                source.Play();
            }
    }
}