using UnityEngine;

public static class CharacterSelection
{
    private const string SELECTED_CHARACTER_KEY = "SelectedCharacterId";

    public static CharacterData GetSelectedCharacter()
    {
        int selectedId = PlayerPrefs.GetInt(SELECTED_CHARACTER_KEY, 1);

        //Loads all available characters
        CharacterData[] characters =
            Resources.LoadAll<CharacterData>("Characters");

        CharacterData defaultCharacter = null;

        //Finds the selected character and identifies the default character
        foreach (CharacterData character in characters)
        {
         
            if (character.characterId == 1)
            {
                defaultCharacter = character;
            }


            if (character.characterId == selectedId)
            {
                return character;
            }
        }

        //Falls back to character 1 if saved selection is invalid
        return defaultCharacter;
    }

    public static void SaveSelectedCharacter(CharacterData character)
    {
        if (character == null)
            return;

        PlayerPrefs.SetInt(
            SELECTED_CHARACTER_KEY,
            character.characterId
        );

        PlayerPrefs.Save();
    }
}