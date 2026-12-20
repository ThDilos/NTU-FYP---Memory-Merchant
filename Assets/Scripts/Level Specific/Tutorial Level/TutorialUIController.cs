using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialUIController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject manualPanel;
    public GameObject settingsPanel;
    [Tooltip("Disable when another scene controller already handles Q / R / Escape.")]
    public bool handleKeyboardInput = true;
    public bool ExternalInputBlocked { get; set; }

    private PlayerInputSystem playerInputSystem;
    private InputAction escapeKey;
    private InputAction toggleManualKey;
    private InputAction toggleSettingsKey;

    void Awake()
    {
        // Set Up UI Control
        playerInputSystem = new PlayerInputSystem();
        escapeKey = playerInputSystem.UI.Cancel;
        toggleManualKey = playerInputSystem.UI.ToggleManual;
        toggleSettingsKey = playerInputSystem.UI.SettingMenu;
    }

    void Start()
    {
        MemoryWorldSettingsController.ApplySavedPreferences();
        CloseAllPanels();
    }

    void OnEnable() => playerInputSystem.UI.Enable();
    void OnDisable() => playerInputSystem.UI.Disable();

    void Update()
    {
        if (ExternalInputBlocked || !handleKeyboardInput)
            return;

        // Q = open / close Settings
        if (toggleSettingsKey.WasPerformedThisFrame())
        {
            ToggleSettings();
        }

        // R = open / close Manual
        if (toggleManualKey.WasPerformedThisFrame())
        {
            ToggleManual();
        }

        // ESC = close everything
        if (escapeKey.WasPerformedThisFrame())
        {
            CloseAllPanels();
        }
    }

    public void ToggleManual()
    {
        if (ExternalInputBlocked) return;
        if (manualPanel == null) return;
        if (manualPanel.activeSelf) CloseManual();
        else OpenManual();
    }

    public void ToggleSettings()
    {
        if (ExternalInputBlocked) return;
        if (settingsPanel == null) return;
        if (settingsPanel.activeSelf) CloseSettings();
        else OpenSettings();
    }

    public void OpenManual()
    {
        if (ExternalInputBlocked) return;
        CloseSettings();
        if (manualPanel == null) return;
        manualPanel.transform.SetAsLastSibling();
        manualPanel.SetActive(true);
    }

    public void CloseManual()
    {
        if (manualPanel != null) manualPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (ExternalInputBlocked) return;
        CloseManual();
        if (settingsPanel == null) return;
        settingsPanel.transform.SetAsLastSibling();
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void CloseAllPanels()
    {
        CloseManual();
        CloseSettings();
    }
}
