using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerCardManager : MonoBehaviour
{
    public TMP_Text playerNameText;
    public TMP_Text abilityNameText;
    public TMP_Text descriptionText;
    public Image characterImage;

    void OnEnable()
    {
        UpdatePlayerCard();
    }

    //Updates the selected character's UI.
    public void UpdatePlayerCard()
    {
        CharacterData selectedCharacter =
            CharacterSelection.GetSelectedCharacter();

        if (selectedCharacter == null)
        {
            Debug.LogWarning("Selected character not found!");
            return;
        }

        playerNameText.text = selectedCharacter.characterName;
        abilityNameText.text = selectedCharacter.abilityName;
        descriptionText.text = selectedCharacter.description;

        characterImage.sprite = selectedCharacter.characterSprite;
        characterImage.preserveAspect = true;

        Debug.Log("Updated Player Card: " + selectedCharacter.characterName);
    }
}