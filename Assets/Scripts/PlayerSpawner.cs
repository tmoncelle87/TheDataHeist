using UnityEngine;
using TMPro;

public class PlayerSpawner : MonoBehaviour
{
    public PlayerController spawnedPlayerController;
    public Transform spawnPoint;
    public LevelManager levelManager;
    public TMP_Text totalCoinScoreText;
    public TMP_Text currentCoinScoreText;

    void Start()
    {
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        //Gets selected character or defaults to character 1
        CharacterData selectedCharacter =
            CharacterSelection.GetSelectedCharacter();

        //Checks that the required references are assigned.
        if (selectedCharacter == null ||
            selectedCharacter.playerPrefab == null ||
            spawnPoint == null ||
            levelManager == null)
        {
            Debug.LogError("PlayerSpawner is missing references!");
            return;
        }

        //Spawns the selected character's prefab at the spawn point.
        GameObject player = Instantiate(
            selectedCharacter.playerPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        //Gets the scripts attached to the spawned player.
        PlayerStateMachine stateMachine =
            player.GetComponent<PlayerStateMachine>();

        PlayerController controller =
            player.GetComponent<PlayerController>();

        //Stops spawning if either required script is missing.
        if (stateMachine == null || controller == null)
        {
            Debug.LogError("Spawned player is missing scripts!");
            Destroy(player);
            return;
        }

        //Assigns the selected character's sprites and animations.
        stateMachine.characterData = selectedCharacter;

        //Connects the spawned player to the scene's manager and UI.
        controller.levelManager = levelManager;
        stateMachine.levelManager = levelManager;
        levelManager.playerStateMachine = stateMachine;
        
        spawnedPlayerController = controller;
        controller.totalCoinScoreText = totalCoinScoreText;
        controller.currentCoinScoreText = currentCoinScoreText;

        Debug.Log("Spawned: " + selectedCharacter.characterName);
    }
}