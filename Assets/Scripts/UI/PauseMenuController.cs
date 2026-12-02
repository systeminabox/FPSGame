using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{

    [SerializeField] private GameObject pauseMenuPanel;
    
    public void OnResumeButtonPressed()
    {
        pauseMenuPanel.SetActive(false);
    }
    public void OnQuitButtonPressed()
    {
        GameManager.Instance.QuitGame();
    }
    public void OnMainMenuButtonPressed()
    {
        SceneManager.LoadScene(0);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (InputManager.Instance.MenuOpenClosedInput)
        {
            
            GameManager.Instance.TogglePause();
            pauseMenuPanel.SetActive(GameManager.Instance.IsGamePaused);
        }
    }
}
