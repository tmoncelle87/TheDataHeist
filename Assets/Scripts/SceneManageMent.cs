using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class AnyKeyStart : MonoBehaviour
{
    private bool inputPressed = false;

    void Update()
    {
        bool keyboardPressed =
            Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame;

        bool mousePressed =
          Mouse.current != null &&
          (Mouse.current.leftButton.wasPressedThisFrame ||
           Mouse.current.rightButton.wasPressedThisFrame);

        if (keyboardPressed || mousePressed)
        {
            inputPressed = true;
        }

        //If an input was detected then the Main menu will load after the key or the mouse button is released
        if (inputPressed)
        {
            bool keyboardReleased =
                Keyboard.current == null ||
                !Keyboard.current.anyKey.isPressed;

            bool mouseReleased =
                Mouse.current == null ||
                (!Mouse.current.leftButton.isPressed &&
                !Mouse.current.rightButton.isPressed);

            if (keyboardReleased && mouseReleased)
            {
                SceneManager.LoadScene("MainMenuScreen");
            }
        }
    }
}