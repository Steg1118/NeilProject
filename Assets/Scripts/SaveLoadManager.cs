using System.IO;
using UnityEngine;

// Explicit "save/load game to disk" feature, driven by the pause menu
// (PauseMenu.cs). Scene-to-scene player state doesn't round-trip through this
// at all - the player object persists via PersistentGameRoot instead.
public class SaveLoadManager : MonoBehaviour
{
    public GameObject player;

    public const int SlotCount = 3;

    static string SlotPath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, "PlayerData_" + slot + ".json");
    }

    public void SaveToSlot(int slot)
    {
        SaveData data = new SaveData();
        data.FillData(player.GetComponent<PlayerMovement>());
        File.WriteAllText(SlotPath(slot), JsonUtility.ToJson(data));
    }

    public void LoadFromSlot(int slot)
    {
        string path = SlotPath(slot);
        if (!File.Exists(path))
        {
            return;
        }

        SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        data.ReturnData(player.GetComponent<PlayerMovement>());
    }

    public bool SlotHasSave(int slot)
    {
        return File.Exists(SlotPath(slot));
    }

    public string GetSlotTimestamp(int slot)
    {
        string path = SlotPath(slot);
        return File.Exists(path) ? File.GetLastWriteTime(path).ToString("g") : null;
    }
}
