using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int level { get; private set; } = 1;
    public int lives { get; private set; } = 3;
    public int score { get; private set; }

    private bool paused;
    private bool transitioning;
    private bool finished;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        lives = KongSettings.StartingLives;
        score = 0;
        level = SceneManager.GetActiveScene().name == "Level2" ? 2 : 1;

        Time.timeScale = 1f;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        transitioning = false;

        if (scene.name != "Level1" && scene.name != "Level2")
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (!finished && !transitioning &&
            Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (finished || transitioning)
        {
            return;
        }

        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;
    }

    public void LevelComplete()
    {
        if (finished || transitioning)
        {
            return;
        }

        score += 1000;

        if (level >= 2)
        {
            StopGame();
        }
        else
        {
            level++;
            ReloadLevel();
        }
    }

    public void LevelFailed()
    {
        if (finished || transitioning)
        {
            return;
        }

        lives--;

        if (lives <= 0)
        {
            StopGame();
        }
        else
        {
            ReloadLevel();
        }
    }

    private void ReloadLevel()
    {
        transitioning = true;
        Invoke(nameof(LoadLevel), 1f);
    }

    private void LoadLevel()
    {
        SceneManager.LoadScene("Level" + level);
    }

    public void StopGame()
    {
        if (finished)
        {
            return;
        }

        finished = true;
        CancelInvoke();

        KongSettings.FinalLevel = level;
        KongSettings.FinalScore = score;
        KongSettings.PendingUpload = true;

        Time.timeScale = 1f;
        SceneManager.LoadScene("exit");
    }

    private void OnGUI()
    {
        if (finished)
        {
            return;
        }

        Matrix4x4 oldMatrix = GUI.matrix;

        GUI.matrix = Matrix4x4.TRS(
            Vector3.zero,
            Quaternion.identity,
            new Vector3(Screen.width / 1920f,
                        Screen.height / 1080f, 1f));

        GUIStyle label = new GUIStyle(GUI.skin.label);
        label.fontSize = 32;
        label.normal.textColor = Color.white;

        GUI.Label(
            new Rect(30, 15, 1600, 60),
            "Player: " + KongSettings.PlayerName +
            "    Level: " + level +
            "    Score: " + score +
            "    Lives: " + lives,
            label);

        GUIStyle button = new GUIStyle(GUI.skin.button);
        button.fontSize = 30;

        if (GUI.Button(new Rect(1660, 20, 230, 65),
                       "Stop", button))
        {
            StopGame();
        }

        GUI.Label(new Rect(30, 1010, 900, 60),
                  "P: Pause / Resume", label);

        if (paused)
        {
            label.alignment = TextAnchor.MiddleCenter;
            label.fontSize = 60;

            GUI.Label(new Rect(360, 450, 1200, 160),
                      "Paused — Press P to resume", label);
        }

        GUI.matrix = oldMatrix;
    }
}