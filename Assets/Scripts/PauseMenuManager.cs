using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager Instance;

    [Header("UI Components")]
    public GameObject pauseMenuPanel;

    private bool isPaused = false;
    private PlayerController playerController;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        playerController = FindAnyObjectByType<PlayerController>();

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool canPause = true;

            if (playerController != null && 
                playerController.ghostObject != null && 
                playerController.ghostObject.gameObject.activeSelf)
                canPause = false;
            else if (playerController != null && playerController.currentlySelectedNode != null)
                canPause = false;
            else canPause = true;

            if(!canPause)
                return;

            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void ResumeGame()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        Debug.Log("Game resumed.");
    }

    public void PauseGame()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = false;
        isPaused = true;
        Debug.Log("Game paused.");
    }

    public void SaveButton()
    {
        if (SaveManager.Instance != null) SaveManager.Instance.SaveGame();
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}