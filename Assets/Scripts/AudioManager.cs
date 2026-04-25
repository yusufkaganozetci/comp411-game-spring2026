using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [Tooltip("Source that will play background music")]
    [SerializeField] private AudioSource musicSource;
    
    [Tooltip("Source that will play sound effects")]
    [SerializeField] private AudioSource sfxSource;
    
    [SerializeField] private AudioClip musicClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); 
    }

    private void Start()
    {
        PlayMusic(musicClip);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;

        if (musicSource.clip == clip) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
    
}