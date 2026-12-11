
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer audioMixer;

    public AudioSource backgroundMusic;
    public AudioSource buttonClickSoundEffects;

    public AudioSource coinCollectSoundEffects;
    public AudioSource deathSoundEffects;
    public AudioSource jumpSoundEffects;
    public AudioSource slideSoundEffects;
    public AudioSource potionSoundEffects;
    public AudioSource collectDataShardSoundEffects;
    private const string MASTER_VOLUME_KEY = "MasterVolume";
    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";
    public AudioSource abilitySoundEffects;

    //Ensures only one AudioManager exists across all scenes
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

        float savedMusicVolume =
            PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);

        float savedSFXVolume =
            PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);
        float savedMasterVolume =
            PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 1f);

        SetMusicVolume(savedMusicVolume);
        SetSFXVolume(savedSFXVolume);
        SetMasterVolume(savedMasterVolume);

        if (backgroundMusic != null)
        {
            backgroundMusic.loop = true;
            backgroundMusic.Play();
        }

        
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
    
    public void PlayCoinCollect()
    {
        if (coinCollectSoundEffects != null)
        {
            coinCollectSoundEffects.PlayOneShot(
                coinCollectSoundEffects.clip
            );
        }
    }

    public void PlayDeathEffect()
    {
        if (deathSoundEffects != null)
        {
            deathSoundEffects.PlayOneShot(
                deathSoundEffects.clip
            );
        }
    }

    public void PlayJumpEffect()
{
    if (jumpSoundEffects != null)
    {
            jumpSoundEffects.PlayOneShot(
            jumpSoundEffects.clip
        );
    }
}
    public void PlaySlideEffect()
    {
        if (slideSoundEffects != null)
        {
            slideSoundEffects.PlayOneShot(
            slideSoundEffects.clip
        );
        }
    }

    public void PlayPotionEffect()
    {
        if (potionSoundEffects != null)
        {
            potionSoundEffects.PlayOneShot(
            potionSoundEffects.clip
        );
        }
    }
    public void PlayDataShardCollectEffect()
    {
        if (collectDataShardSoundEffects != null)
        {
            collectDataShardSoundEffects.PlayOneShot(
            collectDataShardSoundEffects.clip
        );
        }
    }

    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        //Converts slider volume (0-1) to decibels
        float decibels;

        if (volume <= 0f)
        {
            decibels = -80f;
        }
        else
        {
            decibels = Mathf.Log10(volume) * 20f;
        }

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

        //Converts slider volume (0-1) to decibels
        float decibels;

        if (volume <= 0f)
        {
            decibels = -80f;
        }
        else
        {
            decibels = Mathf.Log10(volume) * 20f;
        }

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

        //Converts slider volume (0-1) to decibels
        float decibels;

        if (volume <= 0f)
        {
            decibels = -80f;
        }
        else
        {
            decibels = Mathf.Log10(volume) * 20f;
        }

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
    public void PlayAbilityEffect()
    {
        if (abilitySoundEffects != null)
        {
            abilitySoundEffects.PlayOneShot(
                abilitySoundEffects.clip
            );
        }
    }
}
