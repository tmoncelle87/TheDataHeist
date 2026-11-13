using UnityEngine;

public static class CharacterSelection
{
    private const string SELECTED_CHARACTER_KEY = "SelectedCharacterId";

    public static CharacterData GetSelectedCharacter()
    {
        //Defaults to character 1 if nothing is saved
        int selectedId = PlayerPrefs.GetInt(SELECTED_CHARACTER_KEY, 1);

        //Loads all available characters
        CharacterData[] characters =
            Resources.LoadAll<CharacterData>("Characters");

        CharacterData defaultCharacter = null;

        foreach (CharacterData character in characters)
        {
            //Finds the default character
            if (character.characterId == 1)
            {
                defaultCharacter = character;
            }

            //Returns the selected character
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