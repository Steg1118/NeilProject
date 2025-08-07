using System.IO;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public GameObject player;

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
