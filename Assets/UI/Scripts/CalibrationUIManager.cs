using UnityEngine;

/// <summary>
/// Minimal code to instantiate and destroy calibration menu.
/// UI buttons should handle activating and deactivating other UI components.
/// </summary>
public class CalibrationUIManager : MonoBehaviour
{
    [SerializeField] GameObject calibrationPrefab;
    [SerializeField] RectTransform calibrationParent;
    [SerializeField] InputManager inputManager;

    GameObject calibrationUI;

    void Start()
    {
        inputManager.SwitchToUiControls();
    }

    /// <summary>
    /// Instantiates the calibration menu prefab as a child of the provided parent
    /// </summary>
    public void ToggleCalibration()
    {
        if (calibrationUI == null) {
            calibrationUI = Instantiate(calibrationPrefab, calibrationParent);
            inputManager.calibrationManager = calibrationUI.GetComponentInChildren<CalibrationBeatManager>();
            inputManager.SwitchToCalibrationControls();
            
        } else
        {
            inputManager.SwitchToUiControls(); //! Assumes player exits into another menu
            Destroy(calibrationUI);
        }
    }
}
