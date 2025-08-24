using System.IO;
using UnityEngine;
using System.Collections;
public class SaveLoadManager : MonoBehaviour
{
    public GameObject player;
    public bool isExteriorWorld;

    
    void Awake()
    {

        loadGame();
        if (isExteriorWorld)
        {
            loadPos();
        }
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
    public void savePos()
    {
        PlayerPos data = new PlayerPos();
        data.FillData(player.GetComponent<PlayerMovement>());

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.dataPath + "/PlayerPos.json", json);
    }
   
    public void loadPos()
    {
        string json = File.ReadAllText(Application.dataPath + "/PlayerPos.json");
        PlayerPos data = JsonUtility.FromJson<PlayerPos>(json);

        data.ReturnData(player.GetComponent<PlayerMovement>());
    }


}
