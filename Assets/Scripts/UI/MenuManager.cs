using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject _menuCanvas;
    [SerializeField] private GameObject _settingsCanvas;
    [SerializeField] private GameObject _keyboardControlsCanvas;
    [SerializeField] private GameObject _gamepadControlsCanvas;
    [SerializeField] private GameObject _volumeSettingsCanvas;
    [SerializeField] private GameObject _graphicsCanvas;
    
    [SerializeField] private GameObject _mainMenuFirst;
    [SerializeField] private GameObject _settingsMenuFirst;
    [SerializeField] private GameObject _keyboardControlsMenuFirst;
    [SerializeField] private GameObject _gamepadControlsMenuFirst;
    [SerializeField] private GameObject _volumeSettingsMenuFirst;
    [SerializeField] private GameObject _graphicsMenuFirst;
    
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TextMeshProUGUI sensitivityValue;
    
    [SerializeField] private VolumeSettings volumeSettings;
    
    [SerializeField] private Toggle vsyncToggle, fullscreenToggle;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    
    
    GraphicsManager graphicsManager;
    
    
    
    Resolution[] resolutions;

    private void Start()
    {
        CloseAllMenus();
        graphicsManager = gameObject.AddComponent<GraphicsManager>();
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();
        
        List<string> options = new List<string>();
        foreach (Resolution resolution in resolutions)
        {
            options.Add(resolution.width + " x " + resolution.height);
        }
        resolutionDropdown.AddOptions(options);
        
    }

    private void Update()
    {
        if (InputManager.Instance.MenuOpenClosedInput)
        {
            
            
            if (!GameManager.Instance.IsGamePaused)
            {
                if(SceneManager.GetActiveScene().buildIndex == 0) return;
                Pause();
            }
            else
            {
                Unpause();
            }
        }
    }
    
    #region Pause/Unpause
    public void Pause()
    {
        //Time.timeScale = 0;
        
        GameManager.Instance.PauseGame();
        
        OpenMainMenu();
        
    }

    public void Unpause()
    {
        

        CloseAllMenus();

        if (SceneManager.GetActiveScene().buildIndex == 0) return;
        
        GameManager.Instance.ResumeGame();
    }
    
    #endregion
    
    #region Canvas Actions

    private void OpenMainMenu()
    {
        _menuCanvas.SetActive(true);
        _settingsCanvas.SetActive(false);
        _keyboardControlsCanvas.SetActive(false);
        _gamepadControlsCanvas.SetActive(false);
        _volumeSettingsCanvas.SetActive(false);
        _graphicsCanvas.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_mainMenuFirst);
    }

    private void OpenSettingsMenu()
    {
        _menuCanvas.SetActive(false);
        _settingsCanvas.SetActive(true);
        _keyboardControlsCanvas.SetActive(false);
        _gamepadControlsCanvas.SetActive(false);
        _volumeSettingsCanvas.SetActive(false);
        _graphicsCanvas.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_settingsMenuFirst);
    }
    
    private void CloseAllMenus()
    {
        
        EventSystem.current.SetSelectedGameObject(null);
        _menuCanvas.SetActive(false);
        _settingsCanvas.SetActive(false);
        _keyboardControlsCanvas.SetActive(false);
        _gamepadControlsCanvas.SetActive(false);
        _volumeSettingsCanvas.SetActive(false);
        _graphicsCanvas.SetActive(false);
    }

    private void OpenKeyboardControlsMenu()
    {
        _menuCanvas.SetActive(false);
        _settingsCanvas.SetActive(false);
        _keyboardControlsCanvas.SetActive(true);
        _gamepadControlsCanvas.SetActive(false);
        _volumeSettingsCanvas.SetActive(false);
        _graphicsCanvas.SetActive(false);
        UpdateSensitivity();
        EventSystem.current.SetSelectedGameObject(_keyboardControlsMenuFirst);
    }

    private void OpenGamepadControlsMenu()
    {
        _menuCanvas.SetActive(false);
        _settingsCanvas.SetActive(false);
        _keyboardControlsCanvas.SetActive(false);
        _gamepadControlsCanvas.SetActive(true);
        _volumeSettingsCanvas.SetActive(false);
        _graphicsCanvas.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_gamepadControlsMenuFirst);
    }

    private void OpenVolumeSettingsMenu()
    {
        _menuCanvas.SetActive(false);
        _settingsCanvas.SetActive(false);
        _keyboardControlsCanvas.SetActive(false);
        _gamepadControlsCanvas.SetActive(false);
        _volumeSettingsCanvas.SetActive(true);
        _graphicsCanvas.SetActive(false);
        volumeSettings.UpdateAllSliders();
        EventSystem.current.SetSelectedGameObject(_volumeSettingsMenuFirst);
    }

    private void OpenGraphicsMenu()
    {
        _menuCanvas.SetActive(false);
        _settingsCanvas.SetActive(false);
        _keyboardControlsCanvas.SetActive(false);
        _gamepadControlsCanvas.SetActive(false);
        _volumeSettingsCanvas.SetActive(false);
        _graphicsCanvas.SetActive(true);
        SetupGraphicsMenu();
        EventSystem.current.SetSelectedGameObject(_graphicsMenuFirst);
    }

    private void SetupGraphicsMenu()
    {
        vsyncToggle.isOn = graphicsManager.vsync;
        fullscreenToggle.isOn = graphicsManager.fullscreen;
    }
    
    #endregion

    #region Menu Actions
    public void OnSettingsPressed()
    {
        OpenSettingsMenu();
    }

    public void OnSettingsBackPressed()
    {
        OpenMainMenu();
    }
    
    public void OnResumePressed()
    {
        Unpause();
        
    }
    
    public void OnKeyboardControlsPressed()
    {
        OpenKeyboardControlsMenu();
    }
    
    public void OnGamepadControlsPressed()
    {
        OpenGamepadControlsMenu();
    }

    public void OnSensitivitiesChanged()
    {
        PlayerPrefs.SetFloat("MouseSens", sensitivitySlider.value);
        sensitivityValue.text = sensitivitySlider.value.ToString("F1");
        GameManager.Instance.OnUpdateSensitivity.Invoke(sensitivitySlider.value);
    }

    public void UpdateSensitivity()
    {
        float sensitivity = PlayerPrefs.GetFloat("MouseSens", .1f);
        sensitivitySlider.value = sensitivity;
        sensitivityValue.text = sensitivitySlider.value.ToString("F1");
    }

    public void OnKeyboardBackPressed()
    {
        OpenSettingsMenu();
    }
    public void OnGamepadBackPressed()
    {
        OpenSettingsMenu();
    }

    public void OnQuitPressed()
    {
        //SaveSystem.Save();
        SceneManager.LoadScene(0);
    }
    
    public void OnVolumeSettingsPressed()
    {
        OpenVolumeSettingsMenu();
    }

    public void OnVolumeSettingsBackPressed()
    {
        OpenSettingsMenu();
    }

    public void OnGraphicsPressed()
    {
        OpenGraphicsMenu();
    }
    public void OnGraphicsBackPressed()
    {
        OpenSettingsMenu();
    }

    public void ApplyGraphicsSettings()
    {
        graphicsManager.ApplyVsync(vsyncToggle.isOn);
        graphicsManager.ApplyFullscreen(fullscreenToggle.isOn);
        
        
    }
    
    #endregion
}


public class GraphicsManager : MonoBehaviour
{
    public bool vsync;
    public bool fullscreen;


    private void Start()
    {
        fullscreen = Screen.fullScreen;
        vsync = QualitySettings.vSyncCount > 0;
    }

    public void ApplyVsync(bool value)
    {
        QualitySettings.vSyncCount = value ? 1 : 0;
    }
    
    public void ApplyFullscreen(bool value)
    {
        Screen.fullScreen = value;
    }
}
