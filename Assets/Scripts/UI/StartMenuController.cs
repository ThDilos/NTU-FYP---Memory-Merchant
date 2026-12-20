using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class StartMenuController : MonoBehaviour
{
    [Header("Panel Object Ref")]
    public GameObject settingsPanel;
    public GameObject archivesPanel;

    [Header("Continue (saved tutorial checkpoint)")]
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueLabel;
    [SerializeField] private TMP_Text continueStatus;

    [Header("Archives")]
    [SerializeField] private Button tutorialReplayButton;
    [SerializeField] private TMP_Text archivesStatus;
    [SerializeField] private TMP_Text archivesSubtitle;

    [Header("Settings Controls")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TMP_Text masterVolumeValue;
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Legacy Prologue Panel")]
    [SerializeField] private GameObject prologuePanel;
    
    // Runtime vars
    private const string MasterVolumeKey = "MemoryMerchant.MasterVolume";
    private const string FullscreenKey = "MemoryMerchant.Fullscreen";
    private GameObject activePanel; // Track which panel is opened in current screen
    private bool shopLoading;

    private PlayerInputSystem playerInputSystem;
    private InputAction escapeKey;

    private void Awake()
    {
        if (prologuePanel != null) prologuePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (archivesPanel != null) archivesPanel.SetActive(false);

        RefreshContinue();
        RefreshArchives();

        // AudioListener controls all game audio, including AudioManager sources.
        AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, 1f));
        if (PlayerPrefs.HasKey(FullscreenKey))
            Screen.fullScreen = PlayerPrefs.GetInt(FullscreenKey) != 0;
        SynchronizeSettingsControls();

        playerInputSystem = new PlayerInputSystem();
        escapeKey = playerInputSystem.UI.Cancel;
    }
    void OnEnable() => escapeKey.Enable();

    private void Start()
    {
        if (TutorialRewardBridge.ConsumeArchiveReturn()) OpenArchives();
    }

    // Archive only made to support Tutorial.
    // Need a change in the future when more levels added
    private void RefreshArchives()
    {
        bool unlocked = TutorialProgressSave.HasValidSave;
        if (archivesStatus != null) archivesStatus.text = unlocked
            ? "Completed\nReady to revisit"
            : "Locked\nComplete the tutorial to unlock";
        if (archivesSubtitle != null) archivesSubtitle.text = unlocked
            ? "Revisit your restored memories." : "No memories unlocked yet.";
        if (tutorialReplayButton != null)
        {
            tutorialReplayButton.gameObject.SetActive(true);
            tutorialReplayButton.interactable = unlocked;
            TMP_Text label = tutorialReplayButton.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = unlocked ? "Replay Tutorial" : "Locked";
        }
    }

    private void SynchronizeSettingsControls()
    {
        if (masterVolumeSlider != null) masterVolumeSlider.SetValueWithoutNotify(AudioListener.volume);
        if (masterVolumeValue != null) masterVolumeValue.text = Mathf.RoundToInt(AudioListener.volume * 100f) + "%";
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }
    private void RefreshContinue()
    {
        bool hasSave = TutorialProgressSave.HasValidSave;
        if (continueButton != null) continueButton.interactable = hasSave;
        if (continueStatus != null) continueStatus.gameObject.SetActive(!hasSave);
        if (continueLabel != null) continueLabel.fontSize = hasSave ? 36f : 32f;
    }

    private void Update()
    {
        if (activePanel != null)
        {
            if (escapeKey.WasPerformedThisFrame())
                CloseActivePanel();
            return;
        }
    }

    public void NewGame()
    {
        if (shopLoading || activePanel != null)
            return;
        const string shopScene = "Marcus_TutorialEnvironment";
        if (!Application.CanStreamedLevelBeLoaded(shopScene))
        {
            Debug.LogError("Add Marcus_TutorialEnvironment to the scene build list.", this);
            return;
        }
        // Set the guard before resetting progress or notifying subscribers.
        // The shop owns the animated, player-paced opening dialogue.
        shopLoading = true;
        TutorialRewardBridge.BeginNewGame();
        SceneReturnState.ReturnedFromLevel = null;
        Time.timeScale = 1f;
        if (GameController.Instance != null) GameController.Instance.isPaused = false;
        SceneManager.LoadScene(shopScene);
    }

    public void ContinueGame()
    {
        if (shopLoading || activePanel != null) return;
        if (!Application.CanStreamedLevelBeLoaded("Marcus_TutorialEnvironment"))
        {
            Debug.LogError("Add Marcus_TutorialEnvironment to the scene build list.", this);
            return;
        }
        if (!TutorialRewardBridge.ResumeSavedGame()) { RefreshContinue(); return; }
        shopLoading = true;
        Time.timeScale = 1f;
        if (GameController.Instance != null) GameController.Instance.isPaused = false;
        SceneManager.LoadScene("Marcus_TutorialEnvironment");
    }

    public void OpenArchives()
    {
        RefreshArchives();
        OpenPanel(archivesPanel);
    }
    public void ReplayTutorial()
    {
        if (shopLoading || activePanel != archivesPanel) return;
        const string scene = "Tutorial_MemoryWorld_Marcus";
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError("Add the tutorial Memory World to the scene build list.", this);
            return;
        }
        if (!TutorialRewardBridge.BeginArchiveReplay()) { RefreshArchives(); return; }
        shopLoading = true;
        Time.timeScale = 1f;
        if (GameController.Instance != null) GameController.Instance.isPaused = false;
        SceneManager.LoadScene(scene);
    }

    public void OpenSettings()
    {
        if (shopLoading || activePanel != null) return;
        SynchronizeSettingsControls();
        OpenPanel(settingsPanel);
    }

    private void OpenPanel(GameObject panel)
    {
        if (panel == null || shopLoading || activePanel != null) return;

        activePanel = panel;
        panel.SetActive(true);

        // What is the EventSystem for?
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            Selectable firstControl = panel.GetComponentInChildren<Selectable>();
            if (firstControl != null)
                EventSystem.current.SetSelectedGameObject(firstControl.gameObject);
        }
    }

    public void CloseActivePanel()
    {
        if (activePanel == null)
            return;
        PlayerPrefs.Save();
        activePanel.SetActive(false);
        activePanel = null;
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MasterVolumeKey, AudioListener.volume);
        if (masterVolumeValue != null)
            masterVolumeValue.text = Mathf.RoundToInt(AudioListener.volume * 100f) + "%";
    }

    public void SetFullscreen(bool enabled)
    {
        Screen.fullScreen = enabled;
        PlayerPrefs.SetInt(FullscreenKey, enabled ? 1 : 0);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
        escapeKey.Disable();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) PlayerPrefs.Save();
    }

    public void ExitGame()
    {
        if (shopLoading || activePanel != null)
            return;
        PlayerPrefs.Save();
// Quit Playmode in Unity Editor, close application on Build
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
