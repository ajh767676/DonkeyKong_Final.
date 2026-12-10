using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class KongPreferences : MonoBehaviour
{
    public TMP_InputField nameInput;
    public Slider speedSlider;
    public Slider minSlider;
    public Slider maxSlider;
    public TMP_Dropdown livesDropdown;

    public TMP_Text speedLabel;
    public TMP_Text minLabel;
    public TMP_Text maxLabel;
    public Button playButton;

    private void Start()
    {
        nameInput.text = KongSettings.PlayerName == "Player"
            ? "" : KongSettings.PlayerName;

        speedSlider.value = KongSettings.BarrelSpeed;
        minSlider.value = KongSettings.MinSpawnTime;
        maxSlider.value = KongSettings.MaxSpawnTime;
        livesDropdown.value = KongSettings.StartingLives - 1;
        livesDropdown.RefreshShownValue();

        speedSlider.onValueChanged.AddListener(UpdateLabels);
        minSlider.onValueChanged.AddListener(UpdateLabels);
        maxSlider.onValueChanged.AddListener(UpdateLabels);
        playButton.onClick.AddListener(PlayGame);

        UpdateLabels(0f);
    }

    private void UpdateLabels(float value)
    {
        speedLabel.text =
            "Barrel speed: " + speedSlider.value.ToString("0.0");

        minLabel.text =
            "Minimum seconds between barrels: " +
            minSlider.value.ToString("0.0");

        maxLabel.text =
            "Maximum seconds between barrels: " +
            maxSlider.value.ToString("0.0");
    }

    public void PlayGame()
    {
        string playerName = nameInput.text.Trim();

        KongSettings.PlayerName =
            string.IsNullOrEmpty(playerName) ? "Player" : playerName;

        KongSettings.BarrelSpeed = speedSlider.value;
        KongSettings.MinSpawnTime = minSlider.value;
        KongSettings.MaxSpawnTime =
            Mathf.Max(minSlider.value, maxSlider.value);

        KongSettings.StartingLives = livesDropdown.value + 1;
        KongSettings.PendingUpload = false;

        Time.timeScale = 1f;
        SceneManager.LoadScene("Level1");
    }
}