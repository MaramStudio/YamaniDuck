using UnityEngine;
using UnityEngine.SceneManagement;

public enum InputMode
{
    Touch,
    Voice
}

// public enum KillType
// {
//     Touch,
//     Voice,
//     Danger
// }

[System.Serializable]
public class LevelData
{
    public string sceneName;
    public int ducksToWin;      // عدد البط المطلوب للفوز
    public float duckSpeed;     // سرعة البط في هذه المرحلة
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Input Mode")]
    public InputMode CurrentInputMode;

    // ================== نظام الفلوس ==================
    [Header("Money")]
    public int money;
    public delegate void OnMoneyChanged(int newMoney);
    public event OnMoneyChanged onMoneyChanged;

    // ================== نظام المراحل ==================
    public delegate void OnLevelUnlocked(int unlockedLevel);
    public event OnLevelUnlocked onLevelUnlocked;

    // ================== نظام القلوب والارواح ==================
    [Header("Lives / Hearts")]
    public int maxLives = 3;
    public int currentLives;
    public float lifeRestoreTime = 3600f;
    private float nextLifeTime;

    public delegate void OnLivesChanged(int current, int max);
    public event OnLivesChanged onLivesChanged;

    public delegate void OnLifeCountdown(float remainingSeconds);
    public event OnLifeCountdown onLifeCountdown;

    // ================== نظام البطة ==================
    [Header("Ducks Progress")]
    public int ducksKilled;
    public int ducksToWin;
    public float currentDuckSpeed;
    private bool levelFinished;

    // ================== نظام المراحل ==================
    [Header("Levels")]
    public LevelData[] levels;
    public int currentLevelIndex;
    public string levelCompleteScene = "LevelComplete";

    // ================== اعادة ضبط ==================
    [Header("Debug")]
    public bool resetProgress;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadMoney();
            LoadLives();
            LoadInputMode();

            currentLevelIndex = 0;

            SceneManager.sceneLoaded += OnSceneLoaded;

            onMoneyChanged?.Invoke(money);
            onLivesChanged?.Invoke(currentLives, maxLives);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        HandleLifeCountdown();

        if (resetProgress)
        {
            ResetProgress();
            resetProgress = false;
        }
    }

    // ================== التحكم بالمرحله ==================
    public void StartLevel()
    {
        if (currentLevelIndex < 0 || currentLevelIndex >= levels.Length) return;

        ducksKilled = 0;
        levelFinished = false;

        ducksToWin = levels[currentLevelIndex].ducksToWin;
        currentDuckSpeed = levels[currentLevelIndex].duckSpeed;

        Debug.Log(
            $"Start Level {currentLevelIndex + 1} | Ducks: {ducksToWin} | Speed: {currentDuckSpeed}"
        );
    }

    public void SelectLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= levels.Length) return;

        currentLevelIndex = levelIndex;
        ducksKilled = 0;
        levelFinished = false;

        SceneManager.LoadScene(levels[levelIndex].sceneName);
    }
    public void LoadNextLevel()
    {
        currentLevelIndex++;

        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 0);
        if (currentLevelIndex > unlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", currentLevelIndex);
            PlayerPrefs.Save();
            onLevelUnlocked?.Invoke(currentLevelIndex);
            Debug.Log($"تم فتح المرحلة {currentLevelIndex + 1}!");
        }

        if (currentLevelIndex < levels.Length)
        {
            SceneManager.LoadScene(levels[currentLevelIndex].sceneName);
        }
        else
        {
            SceneManager.LoadScene("GameWin");
        }
    }

    public void ReplayLevel()
    {
        ducksKilled = 0;
        levelFinished = false;

        SceneManager.LoadScene(levels[currentLevelIndex].sceneName);
    }

    // ================== DUCK LOGIC ==================
    public void DuckKilled(KillType type)
    {
        if (levelFinished) return;

        if (type == KillType.Touch || type == KillType.Voice)
        {
            ducksKilled++;
            Debug.Log($"Ducks: {ducksKilled} / {ducksToWin}");

            if (ducksKilled >= ducksToWin)
            {
                levelFinished = true;
                SceneManager.LoadScene(levelCompleteScene);
            }
        }
    }

    // ================== نظام المرحلة ==================
    public void AddMoney(int amount)
    {
        money += amount;
        PlayerPrefs.SetInt("Money", money);
        onMoneyChanged?.Invoke(money);
    }

    public bool SpendMoney(int amount)
    {
        if (money < amount) return false;

        money -= amount;
        PlayerPrefs.SetInt("Money", money);
        onMoneyChanged?.Invoke(money);
        return true;
    }

    void LoadMoney()
    {
        money = PlayerPrefs.GetInt("Money", 0);
    }


    // ================== نظام القلوب ==================
    public void LoseLife(int amount)
    {
        currentLives -= amount;
        if (currentLives < 0) currentLives = 0;

        onLivesChanged?.Invoke(currentLives, maxLives);

        if (currentLives == 0 && UIManager.Instance != null)
        {
            UIManager.Instance.ShowHeartsShop();
            Time.timeScale = 0f;
        }
    }

    public void AddLife(int amount = 1)
    {
        currentLives = Mathf.Clamp(currentLives + amount, 0, maxLives);
        SaveLives();
        onLivesChanged?.Invoke(currentLives, maxLives);
    }

    void HandleLifeCountdown()
    {
        if (currentLives >= maxLives) return;

        float remaining = nextLifeTime - Time.time;
        if (remaining <= 0)
        {
            AddLife();
            nextLifeTime = Time.time + lifeRestoreTime;
        }
        else
        {
            onLifeCountdown?.Invoke(remaining);
        }
    }

    void SaveLives()
    {
        PlayerPrefs.SetInt("Lives", currentLives);
        PlayerPrefs.SetFloat("NextLifeTime", nextLifeTime);
    }

    void LoadLives()
    {
        currentLives = PlayerPrefs.GetInt("Lives", maxLives);
        nextLifeTime = PlayerPrefs.GetFloat("NextLifeTime", Time.time);
    }

    // ================== نظام وضع الإدخال ==================
    public void SetInputMode(InputMode mode)
    {
        CurrentInputMode = mode;
        PlayerPrefs.SetInt("InputMode", (int)mode);
        PlayerPrefs.Save();
    }

    void LoadInputMode()
    {
        CurrentInputMode = (InputMode)PlayerPrefs.GetInt("InputMode", 0);
    }

    // ================== اعادة ضبط البيانات ==================
    public void ResetProgress()
    {
        money = 0;
        PlayerPrefs.SetInt("Money", 0);

        currentLives = maxLives;
        nextLifeTime = Time.time + lifeRestoreTime;
        SaveLives();

        PlayerPrefs.SetInt("UnlockedLevel", 0);
        PlayerPrefs.Save();

        ducksKilled = 0;
        levelFinished = false;

        Debug.Log("Progress Reset");
    }

    // ================== نظام التنقل بين السينات ==================
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        for (int i = 0; i < levels.Length; i++)
        {
            if (scene.name == levels[i].sceneName)
            {
                currentLevelIndex = i;
                StartLevel(); // تصفير العداد + ضبط السرعة
                break;
            }
        }
    }
}
