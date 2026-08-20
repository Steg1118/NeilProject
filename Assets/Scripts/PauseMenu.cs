using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public SaveLoadManager saveLoadManager;
    public TextMeshProUGUI[] slotLabels;
    public string mainMenuSceneName = "opening";

    bool isPaused;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else if (Time.timeScale != 0f)
            {
                Open();
            }
        }
    }

    void Open()
    {
        isPaused = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
        RefreshSlotLabels();
    }

    public void Resume()
    {
        isPaused = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void SaveSlot(int slot)
    {
        saveLoadManager.SaveToSlot(slot);
        RefreshSlotLabels();
    }

    public void LoadSlot(int slot)
    {
        if (!saveLoadManager.SlotHasSave(slot))
        {
            return;
        }
        saveLoadManager.LoadFromSlot(slot);
        Resume();
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitToDesktop()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // Not built yet - wired up as an inert placeholder for now.
    public void SettingsPlaceholder()
    {
    }

    void RefreshSlotLabels()
    {
        if (slotLabels == null)
        {
            return;
        }

        for (int i = 0; i < slotLabels.Length; i++)
        {
            if (slotLabels[i] == null)
            {
                continue;
            }

            int slot = i + 1;
            string timestamp = saveLoadManager.GetSlotTimestamp(slot);
            slotLabels[i].text = timestamp != null ? ("Slot " + slot + ": " + timestamp) : ("Slot " + slot + ": Empty");
        }
    }
}
