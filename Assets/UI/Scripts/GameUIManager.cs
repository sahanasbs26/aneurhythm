using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


/// <summary>
/// Should be attached to the main canvas of a gameplay scene
/// </summary>
public class GameUIManager : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] RectTransform pauseButton;
    [SerializeField] RectTransform pauseMenu;
    [SerializeField] RectTransform settingsMenu;
    [SerializeField] RectTransform winMenu;
    [SerializeField] RectTransform loseMenu;

    [Header("Rhythm Fields")]
    [SerializeField] SongManager songManager;
    [SerializeField] BeatManager beatManager;
    [SerializeField] RectTransform noteScrollerUI;
    [SerializeField] GameObject calibrationPrefab;
    [SerializeField] RectTransform calibrationParent;

    [Header("Player")]
    [SerializeField] InputManager inputManager;
    [SerializeField] PlayerManager playerManager;

    public UnityEvent onStart;


    GameObject calibrationUI;

    void Awake()
    {
        inputManager = GetComponent<InputManager>();
        beatManager = songManager.gameObject.GetComponent<BeatManager>();
    }

    void Start()
    {
        pauseMenu.gameObject.SetActive(false);
        settingsMenu.gameObject.SetActive(false);
        winMenu.gameObject.SetActive(false);
        noteScrollerUI.gameObject.SetActive(true);
        inputManager.SwitchToGameplayControls();
        onStart.Invoke();
    }


    /// <summary>
    /// Instantiates the calibration menu prefab as a child of the provided parent
    /// </summary>
    public void ToggleCalibration()
    {
        if (calibrationUI == null) {
            Debug.Log("Switching to calibrationUI");
            calibrationUI = Instantiate(calibrationPrefab, calibrationParent);
            inputManager.calibrationManager = calibrationUI.GetComponentInChildren<CalibrationBeatManager>();
            pauseMenu.gameObject.SetActive(false);
            settingsMenu.gameObject.SetActive(false);
            Debug.Log("Inputmanager null?: " + inputManager == null);
            inputManager.SwitchToCalibrationControls();
        } else
        {
            inputManager.SwitchToUiControls(); //! Assumes player exits into another menu
            Destroy(calibrationUI);
        }
    }

    public void TogglePauseMenu()
    {
        if (!pauseMenu.gameObject.activeInHierarchy)
        {
            OnPause();
        } else
        {
            OnResume();
        }  
    }

    public void Restart()
    {

        pauseMenu.gameObject.SetActive(false);
        loseMenu.gameObject.SetActive(false);
        noteScrollerUI.gameObject.SetActive(true);
        pauseButton.gameObject.SetActive(true);
        
        inputManager.SwitchToGameplayControls();
        songManager.OnRestart();
        playerManager.OnRestart();
        onStart.Invoke();
    }

    void OnPause()
    {
        pauseMenu.gameObject.SetActive(true);
        settingsMenu.gameObject.SetActive(false);
        noteScrollerUI.gameObject.SetActive(false);
        songManager.OnPause();
        inputManager.SwitchToUiControls();
        if (calibrationUI != null) ToggleCalibration();
    }

    public void ToggleSettings()
    {
        if (calibrationUI != null) ToggleCalibration();
        if (!settingsMenu.gameObject.activeInHierarchy)
        {
            pauseMenu.gameObject.SetActive(false);
            settingsMenu.gameObject.SetActive(true);
        } else
        {
            settingsMenu.gameObject.SetActive(false);
            pauseMenu.gameObject.SetActive(true);
        }
    }

    void OnResume()
    {
        pauseMenu.gameObject.SetActive(false);
        noteScrollerUI.gameObject.SetActive(true);
        songManager.OnResume();
        inputManager.SwitchToGameplayControls();

    }

    public void OnWin()
    {
        winMenu.gameObject.SetActive(true);
        pauseMenu.gameObject.SetActive(false);
        pauseButton.gameObject.SetActive(false);
        noteScrollerUI.gameObject.SetActive(false);
        songManager.OnPause();
        inputManager.SwitchToUiControls();
    }

    public void OnLose()
    {
        loseMenu.gameObject.SetActive(true);
        pauseMenu.gameObject.SetActive(false);
        pauseButton.gameObject.SetActive(false);
        noteScrollerUI.gameObject.SetActive(false);
        songManager.OnPause();
        inputManager.SwitchToUiControls();
    }
}
