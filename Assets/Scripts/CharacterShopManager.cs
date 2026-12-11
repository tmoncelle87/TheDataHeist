
using System;
using TMPro;
using UnityEngine;

public class CharacterShopManager : MonoBehaviour
{
    public PlayerCardManager playerCardManager;
    public TMP_Text abilityNameText;
    public TMP_Text characterNameText;
    public Transform characterSpawnPoint;
    public float characterPreviewScale = 1.2f;

    private GameObject displayedCharacter;

    private CharacterData[] characters;
    private int currentCharacterIndex = 0;

    private void OnEnable()
    {
        //Loads all available characters
        characters = Resources.LoadAll<CharacterData>("Characters");

        if (characters.Length == 0)
        {
            Debug.LogError("No characters found!");
            return;
        }

        //Sorts the characters by their IDs
        Array.Sort(characters, CompareCharacters);

        CharacterData selectedCharacter =
            CharacterSelection.GetSelectedCharacter();

        currentCharacterIndex = 0;

        if (selectedCharacter != null)
        {
            for (int i = 0; i < characters.Length; i++)
            {
                if (characters[i].characterId ==
                    selectedCharacter.characterId)
                {
                    currentCharacterIndex = i;
                    break;
                }
            }
        }

        SpawnCharacter();
    }

    private void OnDisable()
    {
        if (displayedCharacter != null)
        {
            Destroy(displayedCharacter);
            displayedCharacter = null;
        }
    }

    public void NextCharacter()
    {
        if (characters == null || characters.Length == 0)
            return;

        //Moves to the next character
        currentCharacterIndex++;

        if (currentCharacterIndex >= characters.Length)
            currentCharacterIndex = 0;

        SpawnCharacter();
    }

    public void PreviousCharacter()
    {
        if (characters == null || characters.Length == 0)
            return;

        //Moves to the previous character
        currentCharacterIndex--;

        if (currentCharacterIndex < 0)
            currentCharacterIndex = characters.Length - 1;

        SpawnCharacter();
    }

    private void SpawnCharacter()
    {
        CharacterData character = characters[currentCharacterIndex];

        if (character == null ||
            character.playerPrefab == null ||
            characterSpawnPoint == null)
        {
            Debug.LogError("Character or spawn point is missing!");
            return;
        }

        //Updates the displayed character's information
        if (abilityNameText != null)
        {
            abilityNameText.text = "Ability: " +  character.abilityName;
        }

        if (characterNameText != null)
        {
            characterNameText.text = "Name: " + character.characterName;
        }

        //Removes the previous character
        if (displayedCharacter != null)
        {
            Destroy(displayedCharacter);
        }

        //Spawns the new character
        displayedCharacter = Instantiate(
            character.playerPrefab,
            characterSpawnPoint.position,
            characterSpawnPoint.rotation
        );
        PlayerStateMachine stateMachine =
            displayedCharacter.GetComponent<PlayerStateMachine>();

        //Assigns the character's sprites and animations
        if (stateMachine != null)
        {
            stateMachine.characterData = character;
        }

        displayedCharacter.transform.localScale *= characterPreviewScale;

        //Disables gameplay controls
        PlayerController controller =
            displayedCharacter.GetComponent<PlayerController>();

        if (controller != null)
            controller.enabled = false;

        //Stops physics and gravity
        Rigidbody2D rb =
            displayedCharacter.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        //Freezes the character's animation
        Animator animator =
            displayedCharacter.GetComponentInChildren<Animator>();

        if (animator != null)
            animator.speed = 0f;

        Debug.Log("Displaying: " + character.characterName);
    }
    private int CompareCharacters(CharacterData a, CharacterData b)
    {
        return a.characterId.CompareTo(b.characterId);
    }
    public void SelectCharacter()
    {
        CharacterSelection.SaveSelectedCharacter(
            characters[currentCharacterIndex]
        );

        playerCardManager.UpdatePlayerCard();
    }
}
