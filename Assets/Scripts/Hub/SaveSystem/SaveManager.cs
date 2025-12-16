using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class SaveManager : MonoBehaviour
{
    [Header("Save File Name")]
    public string saveFileName = "saveData.json";

    public static SaveManager Instance { get; private set; }

    private string savePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        savePath = Path.Combine(Application.persistentDataPath, saveFileName);
    }

    private void Start()
    {
        LoadGame();
    }

    public void SaveGame()
    {
        Debug.Log("Saving game...");
        GameSaveData saveData = new GameSaveData();
        saveData.resources = HubResourcesManager.Instance.GetResourceDataForSave();
        saveData.hiredHeroes = HiredHeroManager.Instance.GetHiredHeroesForSave();

        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(savePath, json);
        Debug.Log($"Game saved to {savePath}");
    }

    public void LoadGame()
    {
        Debug.Log("Loading game...");
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("Save file does not exist!");
            return;
        }

        string json = File.ReadAllText(savePath);
        GameSaveData saveData = JsonUtility.FromJson<GameSaveData>(json);

        if (saveData == null)
        {
            Debug.LogError("Failed to deserialize save data with JsonUtility.");
            return;
        }

        HubResourcesManager.Instance.ApplyResourceDataFromSave(saveData.resources);
        HiredHeroManager.Instance.ApplyHiredHeroesFromSave(saveData.hiredHeroes);

        Debug.Log("Game loaded successfully.");
    }
}

[System.Serializable]
public class GameSaveData
{
    public ResourceData resources;
    public List<HiredHeroSaveData> hiredHeroes;
}