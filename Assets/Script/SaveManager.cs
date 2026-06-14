using UnityEngine;

public static class SaveManager
{
    const string SAVE_KEY = "MergeSave";

    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(SAVE_KEY, json);

        PlayerPrefs.Save();
    }

    public static SaveData Load()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
            return null;

        return JsonUtility.FromJson<SaveData>(
            PlayerPrefs.GetString(SAVE_KEY));
    }
    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey("MergeSave");
    }
}