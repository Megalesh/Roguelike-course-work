using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public GameObject settingsPanel;
    public Button settingsButton;
    public Button closeButton;
    public Button applyButton;
    public Button resetButton;

    private SettingsManager settingsManager;

    void Start()
    {
        settingsManager = FindObjectOfType<SettingsManager>();

        settingsButton.onClick.AddListener(OpenSettings);
        closeButton.onClick.AddListener(CloseSettings);
        applyButton.onClick.AddListener(ApplySettings);
        resetButton.onClick.AddListener(ResetSettings);

        settingsPanel.SetActive(false);
    }

    void OpenSettings()
    {
        settingsPanel.SetActive(true);
        settingsManager.LoadSettings();
    }

    void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    void ApplySettings()
    {
        settingsManager.SaveSettings();
        Debug.Log("Настройки применены и сохранены!");
    }

    void ResetSettings()
    {
        settingsManager.ResetToDefaults();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && settingsPanel.activeInHierarchy)
        {
            CloseSettings();
        }
    }
}