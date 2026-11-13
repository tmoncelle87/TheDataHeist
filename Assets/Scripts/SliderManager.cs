using UnityEngine;
using UnityEngine.UI;

public class SliderManager : MonoBehaviour
{
    //References the audio sliders in the Options menu
    public Slider musicSlider;
    public Slider masterSlider;
    public Slider sfxSlider;

    private void Start()
    {
        LoadSliders();
    }

    private void OnEnable()
    {
        LoadSliders();
    }

    private void LoadSliders()
    {
        if (AudioManager.Instance == null)
            return;

        //Loads the saved music volume into the slider
        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(
                AudioManager.Instance.GetMusicVolume()
            );
        }

        //Loads the saved SFX volume into the slider
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(
                AudioManager.Instance.GetSFXVolume()
            );
        }

        //Loads the saved master volume into the slider
        if (masterSlider != null)
        {
            masterSlider.SetValueWithoutNotify(
                AudioManager.Instance.GetMasterVolume()
            );
        }
    }

    //Called by the Music slider when its value changes
    public void ChangeMusicVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(volume);
        }
    }

    //Called by the SFX slider when its value changes
    public void ChangeSFXVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(volume);
        }
    }

    //Called by the Master slider when its value changes
    public void ChangeMasterVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(volume);
        }
    }
}