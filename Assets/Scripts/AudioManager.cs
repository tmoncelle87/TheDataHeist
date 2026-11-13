
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer audioMixer;

    public AudioSource backgroundMusic;
    public AudioSource buttonClickSoundEffects;
    private const string MASTER_VOLUME_KEY = "MasterVolume";
    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Load saved volume settings
        float savedMusicVolume =
            PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);

        float savedSFXVolume =
            PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);

        SetMusicVolume(savedMusicVolume);
        SetSFXVolume(savedSFXVolume);

        // Start background music
        if (backgroundMusic != null)
        {
            backgroundMusic.loop = true;
            backgroundMusic.Play();
        }

        float savedMasterVolume =
    PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 1f);

        SetMasterVolume(savedMasterVolume);
    }

    public void PlayButtonClick()
    {
        if (buttonClickSoundEffects != null)
        {
            buttonClickSoundEffects.PlayOneShot(
                buttonClickSoundEffects.clip
            );
        }
    }

    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        // Convert slider volume (0-1) to decibels
        float decibels = volume <= 0f
            ? -80f
            : Mathf.Log10(volume) * 20f;

        if (audioMixer != null &&
            audioMixer.SetFloat("MusicVolume", decibels))
        {
            PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, volume);
            PlayerPrefs.Save();
        }
    }

    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        float decibels = volume <= 0f
            ? -80f
            : Mathf.Log10(volume) * 20f;

        if (audioMixer != null &&
            audioMixer.SetFloat("SFXVolume", decibels))
        {
            PlayerPrefs.SetFloat(SFX_VOLUME_KEY, volume);
            PlayerPrefs.Save();
        }
    }

    public float GetMusicVolume()
    {
        return PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);
    }

    public float GetSFXVolume()
    {
        return PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);
    }
    public void SetMasterVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        float decibels = volume <= 0f
            ? -80f
            : Mathf.Log10(volume) * 20f;

        if (audioMixer != null &&
            audioMixer.SetFloat("MasterVolume", decibels))
        {
            PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, volume);
            PlayerPrefs.Save();
        }
    }

    public float GetMasterVolume()
    {
        return PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 1f);
    }
}
