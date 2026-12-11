using UnityEngine;
using TMPro; 

public class GraphicsController : MonoBehaviour
{
    public GameObject resolutionSection;
    public GameObject vSyncToggleOn;
    public GameObject vSyncToggleOff;
    public GameObject fullscreenToggleOn;
    public GameObject fullscreenToggleOff;
    public TMP_Dropdown resolutionDropdown;
    public int resolution1Width = 1920;
    public int resolution1Height = 1080;
    public int resolution2Width = 1600;
    public int resolution2Height = 900;
    public int resolution3Width = 1280;
    public int resolution3Height = 720;
    //The code checks on startup what the players choices were in the graphics menu and reloads the correct UI
    void Start()
    {
        UpdateResolutionDropdownText();

        if (PlayerPrefs.HasKey("VSync"))
        {
            bool isVsyncOn = PlayerPrefs.GetInt("VSync") == 1;
            SetVSync(isVsyncOn);

            //Forces the correct V sync toggle button to show even when switching in and out of scenes via navigational buttons
            if (vSyncToggleOn != null)
            {
                vSyncToggleOn.SetActive(isVsyncOn);
            }

            if (vSyncToggleOff != null)
            {
                vSyncToggleOff.SetActive(!isVsyncOn);
            }
        }

        if (PlayerPrefs.HasKey("Fullscreen"))
        {
            bool isFullscreenOn = PlayerPrefs.GetInt("Fullscreen") == 1;
            SetFullscreen(isFullscreenOn);

            //Forces the correct full screen toggle button to show even when switching in and out of scenes via navigational buttons
            if (fullscreenToggleOn != null)
            {
                fullscreenToggleOn.SetActive(isFullscreenOn);
            }

            if (fullscreenToggleOff != null)
            {
                fullscreenToggleOff.SetActive(!isFullscreenOn);
            }
        }

        if (PlayerPrefs.HasKey("Resolution"))
        {
            int resIndex = PlayerPrefs.GetInt("Resolution");
            SetResolution(resIndex);

            if (resolutionDropdown != null)
            {
                resolutionDropdown.SetValueWithoutNotify(resIndex);
            }
        }
    }

    public void SetVSync(bool isVSyncOn)
    {
        if (isVSyncOn)
        {
            PlayerPrefs.SetInt("VSync", 1);
            QualitySettings.vSyncCount = 1;
        }
        else
        {
            PlayerPrefs.SetInt("VSync", 0);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
        }

        PlayerPrefs.Save();
    }

    public void SetFullscreen(bool isFullscreen)
    {
        if (isFullscreen)
        {
            PlayerPrefs.SetInt("Fullscreen", 1);
        }
        else
        {
            PlayerPrefs.SetInt("Fullscreen", 0);
        }

        PlayerPrefs.Save();

        Screen.fullScreen = isFullscreen;

        if (resolutionSection != null)
        {
            resolutionSection.SetActive(!isFullscreen);
        }
    }

    private void UpdateResolutionDropdownText()
    {
        if (resolutionDropdown == null)
            return;

        resolutionDropdown.ClearOptions();

        //Creates the dropdown text using the resolution values set in Unity
        var resolutionOptions = new System.Collections.Generic.List<string>
    {
        resolution1Width + " x " + resolution1Height,
        resolution2Width + " x " + resolution2Height,
        resolution3Width + " x " + resolution3Height
    };

        resolutionDropdown.AddOptions(resolutionOptions);
        resolutionDropdown.RefreshShownValue();
    }
    public void SetResolution(int dropdownIndex)
    {
        PlayerPrefs.SetInt("Resolution", dropdownIndex);
        PlayerPrefs.Save();
        switch (dropdownIndex)
        {
            case 0:
                Screen.SetResolution(resolution1Width, resolution1Height, Screen.fullScreen);
                break;
            case 1:
                Screen.SetResolution(resolution2Width, resolution2Height, Screen.fullScreen);
                break;
            case 2:
                Screen.SetResolution(resolution3Width, resolution3Height, Screen.fullScreen);
                break;
        }
    }


}