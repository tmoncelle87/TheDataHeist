using UnityEngine;
using UnityEngine.UI;

public class SliderManager : MonoBehaviour
{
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

    //Grabs and loads volume settings into sliders
    private void LoadSliders()
    {
        if (AudioManager.Instance == null)
            return;

        
        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(
                AudioManager.Instance.GetMusicVolume()
            );
        }

       
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(
                AudioManager.Instance.GetSFXVolume()
            );
        }

        
        if (masterSlider != null)
        {
            masterSlider.SetValueWithoutNotify(
                AudioManager.Instance.GetMasterVolume()
            );
        }
    }

   
    public void ChangeMusicVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(volume);
        }
    }

    
    public void ChangeSFXVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(volume);
        }
    }

    
    public void ChangeMasterVolume(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(volume);
        }
    }
}