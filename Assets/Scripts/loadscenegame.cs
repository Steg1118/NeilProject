using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class loadscenegame : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadScene()
    {
        
        SceneManager.LoadScene("Game");
        Time.timeScale = 1;
    }
}
