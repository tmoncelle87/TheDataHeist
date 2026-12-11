using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlsManagerScript : MonoBehaviour
{
    public TMP_Text jumpText;
    public TMP_Text slideText;
    public TMP_Text activateText;
    public TMP_Text potionText;

    private KeyCode jumpKeycode;
    private KeyCode slideKeycode;
    private KeyCode activateKeycode;
    private KeyCode potionKeycode;

    private string actionToRebind = "";

    void Start()
    {
        //Loads saved keys from PlayerPrefs, applying standard defaults just in case
        jumpKeycode = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("JumpKey", "Space"));
        slideKeycode = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("SlideKey", "W"));
        activateKeycode = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ActivateKey", "E"));
        potionKeycode = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("PotionKey", "Q"));

        UpdateButtonText();
    }


    void Update()
    {
        if (actionToRebind == "")
            return;

        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            foreach (var keyControl in Keyboard.current.allKeys)
            {
                if (keyControl.wasPressedThisFrame)
                {
                    if (Enum.TryParse(
                        keyControl.keyCode.ToString(),
                        out KeyCode currentKeycode))
                    {
                        SaveNewKeybind(currentKeycode);
                        return;
                    }
                }
            }
        }

        //Grabs Mouse input
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                SaveNewKeybind(KeyCode.Mouse0);
                return;
            }

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                SaveNewKeybind(KeyCode.Mouse1);
                return;
            }

            if (Mouse.current.middleButton.wasPressedThisFrame)
            {
                SaveNewKeybind(KeyCode.Mouse2);
                return;
            }
        }
    }

    //Once a player clicks a button then they enter the keybind
    public void StartRebindingProcess(string actionName)
    {
        actionToRebind = actionName;
        Debug.Log("Waiting for you to press a key for: " + actionName);

        //This changes the textbox so the player knows to enter a keybind
        if (actionName == "Jump" && jumpText != null) {
            jumpText.text = "Press Key...";
        }
        else if (actionName == "Slide" && slideText != null)
        {
            slideText.text = "Press Key...";
        }
        else if (actionName == "Activate" && activateText != null)
        {
            activateText.text = "Press Key...";
        }
        else if (actionName == "Potion" && potionText != null)
        {
            potionText.text = "Press Key...";
        }
    }

 
    private void SaveNewKeybind(KeyCode newKeycode)
    {
        //Checks if the key is already used by a different action
        if ((newKeycode == jumpKeycode && actionToRebind != "Jump") ||
            (newKeycode == slideKeycode && actionToRebind != "Slide") ||
            (newKeycode == activateKeycode && actionToRebind != "Activate") ||
            (newKeycode == potionKeycode && actionToRebind != "Potion") ||
            newKeycode == KeyCode.Escape)
        {
            Debug.Log("That key is already in use! Try a different one.");
            actionToRebind = ""; //Stops listening for new keybind
            UpdateButtonText();  //Resets the UI back to the old keybind
            return; //Exits the method immediately so the reused keybind doesn't save
        }

        if (actionToRebind == "Jump")
        {
            jumpKeycode = newKeycode;
            PlayerPrefs.SetString("JumpKey", newKeycode.ToString());
        }
        else if (actionToRebind == "Slide")
        {
            slideKeycode = newKeycode;
            PlayerPrefs.SetString("SlideKey", newKeycode.ToString());
        }
        else if (actionToRebind == "Activate")
        {
            activateKeycode = newKeycode;
            PlayerPrefs.SetString("ActivateKey", newKeycode.ToString());
        }
        else if (actionToRebind == "Potion")
        {
            potionKeycode = newKeycode;
            PlayerPrefs.SetString("PotionKey", newKeycode.ToString());
        }
        PlayerPrefs.Save();

        Debug.Log("Successfully saved " + actionToRebind + " as the " + newKeycode.ToString() + " key!");

        //Resets our tracking variable so the game stops listening for new keys
        actionToRebind = "";

        UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        if (jumpText != null)
            jumpText.text = jumpKeycode.ToString();

        if (slideText != null)
            slideText.text = slideKeycode.ToString();

        if (activateText != null)
            activateText.text = activateKeycode.ToString();
        if (potionText != null)
            potionText.text = potionKeycode.ToString();
    }



}
