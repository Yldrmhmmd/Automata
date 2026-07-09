using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenuManager : MonoBehaviour
{
    public static bool ShouldLoadSaveOnStart = false;

    [Header("Scene Settings")]
    public string gameSceneName = "GameScene";

    public void NewGame()
    {
        ShouldLoadSaveOnStart = false;

        /*
        string path = Application.persistentDataPath + "/factory_save.json";
        if (File.Exists(path)) File.Delete(path);
        */

        LoadingScreen.Instance.LoadSceneAsync(gameSceneName);
    }

    public void ContinueGame()
    {
        string path = Application.persistentDataPath + "/factory_save.json";

        if (!File.Exists(path))
        {
            Debug.LogWarning("No save file found! Cannot continue game.");
            return;
        }

        ShouldLoadSaveOnStart = true;
        LoadingScreen.Instance.LoadSceneAsync(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}