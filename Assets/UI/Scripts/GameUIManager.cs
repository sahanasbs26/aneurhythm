using UnityEngine;


/// <summary>
/// Should be attached to the main canvas of a gameplay scene
/// </summary>
public class GameUIManager : MonoBehaviour
{
    [SerializeField] RectTransform pauseMenu;
    [SerializeField] GameObject calibrationPrefab;
    [SerializeField] RectTransform calibrationParent;
    [SerializeField] SongManager songManager;
    [SerializeField] BeatManager beatManager;
    [SerializeField] InputManager inputManager;
    [SerializeField] PlayerManager playerManager;
    [SerializeField] RectTransform settingsMenu;

    GameObject calibrationUI;

    void Awake()
    {
        inputManager = GetComponent<InputManager>();
        pauseMenu.gameObject.SetActive(false);
        settingsMenu.gameObject.SetActive(false);
        beatManager = songManager.gameObject.GetComponent<BeatManager>();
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
        inputManager.SwitchToGameplayControls();
        songManager.OnRestart();
        playerManager.OnRestart();
    }

    void OnPause()
    {
        pauseMenu.gameObject.SetActive(true);
        settingsMenu.gameObject.SetActive(false);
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
        songManager.OnResume();
        inputManager.SwitchToGameplayControls();

    }

}
