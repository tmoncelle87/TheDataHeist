using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerCardManager : MonoBehaviour
{
    [Header("Character UI")]
    public TMP_Text playerNameText;
    public TMP_Text abilityNameText;
    public TMP_Text descriptionText;
    public Image characterImage;

    private const string SELECTED_CHARACTER_KEY = "SelectedCharacterId";

    void OnEnable()
    {
        UpdatePlayerCard();
    }

    public void UpdatePlayerCard()
    {
        //Gets the saved selected character ID
        int selectedId = PlayerPrefs.GetInt(
            SELECTED_CHARACTER_KEY, 1
        );

        //Loads all CharacterData ScriptableObjects
        CharacterData[] characters =
            Resources.LoadAll<CharacterData>("Characters");

        CharacterData selectedCharacter = null;

        //Finds the selected character
        foreach (CharacterData character in characters)
        {
            if (character.characterId == selectedId)
            {
                selectedCharacter = character;
                break;
            }
        }

        if (selectedCharacter == null)
        {
            Debug.LogWarning("Selected character not found!");
            return;
        }

        //Updates the character information
        playerNameText.text = selectedCharacter.characterName;
        abilityNameText.text = selectedCharacter.abilityName;
        descriptionText.text = selectedCharacter.description;

        //Updates the character's standard sprite
        characterImage.sprite = selectedCharacter.characterSprite;
        characterImage.preserveAspect = true;
    }
    public void SelectCharacter(int characterId)
    {
        //Loads all available characters
        CharacterData[] characters =
            Resources.LoadAll<CharacterData>("Characters");

        foreach (CharacterData character in characters)
        {
            //Finds the character the player selected
            if (character.characterId == characterId)
            {
                //Saves the selected character
                CharacterSelection.SaveSelectedCharacter(character);

                //Updates the shop's character card
                UpdatePlayerCard();

                Debug.Log("Selected Character: " + character.characterName);
                return;
            }
        }

        Debug.LogWarning("Character ID not found: " + characterId);
    }
}