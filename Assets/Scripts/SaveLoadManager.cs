using System.IO;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public GameObject player;
    void Start()
    {
        string path = Path.Combine(Application.persistentDataPath, "PlayerData.json");

        if (File.Exists(path))
        {
            Debug.Log("Save file found. Loading game.");
            loadGame();
        }
        else
        {
            Debug.Log("No save file found. Skipping LoadGame.");
        }
    }
    void Update()
    {
        saveGame();
    }
    public void saveGame()
    {
        SaveData data = new SaveData();
        data.FillData(player.GetComponent<PlayerMovement>());

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.dataPath + "/PlayerData.json", json);
    }
    public void loadGame()
    {
        string json = File.ReadAllText(Application.dataPath + "/PlayerData.json");
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        data.ReturnData(player.GetComponent<PlayerMovement>());
    }
}
