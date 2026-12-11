
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonManager : MonoBehaviour
{
    public int levelNumber;

    public Button levelButton;
    public Image buttonImage;
    public Image dataShard;
    public Image lockIcon;

    public Color lockedColor1 = new Color32(80, 20, 82, 255);
    public Color lockedColor2 = new Color32(105, 35, 110, 255);

    public float pulseSpeed = 2f;
    private bool isUnlocked;

    private void OnEnable()
    {
        UpdateButton();
    }

    private void Update()
    {

        if (!isUnlocked)
        {
            //Uses a sine wave converted from -1 to 1 into a range of 0 to 1
            //Pulse speed controls the frequency, and level number offsets the timing
            float pulse = (Mathf.Sin(
                Time.unscaledTime * pulseSpeed + levelNumber * 0.5f
            ) + 1f) / 2f;

            //Smoothly transitions between the two locked colors
            buttonImage.color = Color.Lerp(
                lockedColor1, lockedColor2, pulse);
        }
    }

    public void UpdateButton()
    {
        int highestUnlockedLevel =
            PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        isUnlocked = levelNumber <= highestUnlockedLevel;
        levelButton.interactable = isUnlocked;
        lockIcon.enabled = !isUnlocked;
        dataShard.enabled = LevelTracker.IsLevelCompleted(levelNumber);
    }
}
