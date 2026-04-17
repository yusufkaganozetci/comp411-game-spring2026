using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton yapısı: Her yerden kolayca ulaşmak için
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [Tooltip("Arka plan müziğini çalacak kaynak")]
    [SerializeField] private AudioSource musicSource;
    
    [Tooltip("Ses efektlerini (zıplama, vurma) çalacak kaynak")]
    [SerializeField] private AudioSource sfxSource;
    
    [SerializeField] private AudioClip musicClip;

    private void Awake()
    {
        // Sahnede zaten bir AudioManager varsa yenisini yok et
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // Sihirli Kod: Sahne değiştiğinde bu objeyi (ve müziği) yok etme!
        DontDestroyOnLoad(gameObject); 
    }

    private void Start()
    {
        PlayMusic(musicClip);
    }

    // ----- EFEKT (SFX) YÖNETİMİ -----
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            // PlayOneShot, aynı anda birden fazla sesin üst üste çalmasına izin verir
            sfxSource.PlayOneShot(clip);
        }
    }

    // ----- MÜZİK (BGM) YÖNETİMİ -----
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;

        // Eğer çalması istenen müzik zaten şu an çalan müzikse, baştan başlatma!
        // (Bu sayede aynı müzikli bir sahneye geçince veya bölümü baştan başlatınca müzik kesilmez)
        if (musicSource.clip == clip) return;

        musicSource.clip = clip;
        musicSource.loop = true; // Müzik sürekli başa sarsın
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
}