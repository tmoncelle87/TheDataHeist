using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCharacter",
    menuName = "Data Heist/Character Data"
)]
//Stores the properties and abilities of each playable character.
public class CharacterData : ScriptableObject
{
    public int characterId = 1;
    public GameObject playerPrefab;
    public string characterName;
    public string description;
    public Sprite abilitySprite;
    public string abilityName;
    public AbilityType abilityType;

    public string abilityDescription;

    public Sprite characterSprite;
    public AnimationClip runAnimation;
    public Sprite slideSprite;
    public Sprite jumpSprite;

    public float jumpForce = 12f;

    public bool unlocked = false;

    public enum AbilityType
    {
        None,
        DoubleJump,
        Magnet,
        Dash
     
    }
}