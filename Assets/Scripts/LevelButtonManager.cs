
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonManager : MonoBehaviour
{
    public int levelNumber;

    public Button levelButton;
    public Image buttonImage;
    public Image dataShard;
    public Image lockIcon;

    // Colors for unlocked levels
    public Color unlockedColor1 = new Color32(137, 56, 140, 255);
    public Color unlockedColor2 = new Color32(175, 75, 180, 255);

    // Colors for locked levels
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
        // Creates a smooth color transition
        float pulse = (Mathf.Sin(
            Time.unscaledTime * pulseSpeed + levelNumber * 0.5f
        ) + 1f) / 2f;

        // Changes colors depending on whether the level is unlocked
        if (isUnlocked)
        {
            buttonImage.color = Color.Lerp(
                unlockedColor1, unlockedColor2, pulse);
        }
        else
        {
            buttonImage.color = Color.Lerp(
                lockedColor1, lockedColor2, pulse);
        }
    }

    public void UpdateButton()
    {
        // Gets the highest unlocked level
        int highestUnlockedLevel =
            PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        // Checks if this level is unlocked
        isUnlocked = levelNumber <= highestUnlockedLevel;

        // Disables the button if the level is locked
        levelButton.interactable = isUnlocked;

        // Shows the lock icon if the level is locked
        lockIcon.enabled = !isUnlocked;

        // Shows the data shard only if the level is completed
        dataShard.enabled = LevelTracker.IsLevelCompleted(levelNumber);
    }
}
