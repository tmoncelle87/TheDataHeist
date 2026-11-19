
using System;
using TMPro;
using UnityEngine;

public class CharacterShopManager : MonoBehaviour
{
    public TMP_Text abilityNameText;
    public Transform characterSpawnPoint;
    public float characterPreviewScale = 1.2f;

    private GameObject displayedCharacter;

    private CharacterData[] characters;
    private int currentCharacterIndex = 0;

    private void OnEnable()
    {
        // Loads all available characters
        characters = Resources.LoadAll<CharacterData>("Characters");

        if (characters.Length == 0)
        {
            Debug.LogError("No characters found!");
            return;
        }

        // Sorts the characters by their IDs
        Array.Sort(characters, (a, b) =>
            a.characterId.CompareTo(b.characterId));

        // Finds the currently selected character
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
        // Removes the preview when the shop closes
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

        // Moves to the next character
        currentCharacterIndex++;

        if (currentCharacterIndex >= characters.Length)
            currentCharacterIndex = 0;

        SpawnCharacter();
    }

    public void PreviousCharacter()
    {
        if (characters == null || characters.Length == 0)
            return;

        // Moves to the previous character
        currentCharacterIndex--;

        if (currentCharacterIndex < 0)
            currentCharacterIndex = characters.Length - 1;

        SpawnCharacter();
    }

    private void SpawnCharacter()
    {
        CharacterData character = characters[currentCharacterIndex];

        //Updates the displayed character's ability name
        if (abilityNameText != null)
        {
            abilityNameText.text = character.abilityName;
        }

        if (character == null ||
            character.playerPrefab == null ||
            characterSpawnPoint == null)
        {
            Debug.LogError("Character or spawn point is missing!");
            return;
        }

        // Removes the previous character
        if (displayedCharacter != null)
        {
            Destroy(displayedCharacter);
        }

        // Spawns the new character
        displayedCharacter = Instantiate(
            character.playerPrefab,
            characterSpawnPoint.position,
            characterSpawnPoint.rotation
        );
        // Gets the spawned character's state machine
        PlayerStateMachine stateMachine =
            displayedCharacter.GetComponent<PlayerStateMachine>();

        // Assigns the character's sprites and animations
        if (stateMachine != null)
        {
            stateMachine.characterData = character;
        }

        // Makes the character larger for the shop
        displayedCharacter.transform.localScale *= characterPreviewScale;

        // Disables gameplay controls
        PlayerController controller =
            displayedCharacter.GetComponent<PlayerController>();

        if (controller != null)
            controller.enabled = false;

        // Stops physics and gravity
        Rigidbody2D rb =
            displayedCharacter.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        // Freezes the character's animation
        Animator animator =
            displayedCharacter.GetComponentInChildren<Animator>();

        if (animator != null)
            animator.speed = 0f;

        Debug.Log("Displaying: " + character.characterName);
    }
}
