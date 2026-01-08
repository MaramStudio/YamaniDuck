using UnityEngine;

public enum InputMode
{
    Touch,
    Voice
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Input Mode")]
    public InputMode CurrentInputMode;

    // ================== Money ==================
    [Header("Money")]
    public int money;

    public delegate void OnMoneyChanged(int newMoney);
    public event OnMoneyChanged onMoneyChanged;

    // ================== Lives / Hearts ==================
    [Header("Lives / Hearts")]
    public int maxLives = 3;
    public int currentLives;

    public float lifeRestoreTime = 3600f;
    private float nextLifeTime;

    public delegate void OnLivesChanged(int current, int max);
    public event OnLivesChanged onLivesChanged;

    public delegate void OnLifeCountdown(float remainingSeconds);
    public event OnLifeCountdown onLifeCountdown;

    // ================== Debug / Reset ==================
    [Header("Debug / Reset")]
    public bool resetProgress;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // **تحميل القيم قبل أي شيء**
            LoadMoney();
            LoadLives();
            LoadInputMode();

            // تحديث واجهات UI فوراً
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

    // ================== Input Mode ==================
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

    // ================== Money ==================
    public void AddMoney(int amount)
    {
        money += amount;
        SaveMoney();
        onMoneyChanged?.Invoke(money);
    }

    public bool SpendMoney(int amount)
    {
        if (money < amount)
            return false;

        money -= amount;
        SaveMoney();
        onMoneyChanged?.Invoke(money);
        return true;
    }

    void SaveMoney()
    {
        PlayerPrefs.SetInt("Money", money);
    }

    void LoadMoney()
    {
        // إذا لم توجد قيمة محفوظة، استخدم 0
        money = PlayerPrefs.GetInt("Money", 0);
    }

    // ================== Lives / Hearts ==================
    public void LoseLife(int amount)
    {
        currentLives -= amount;
        if (currentLives < 0) currentLives = 0;

        onLivesChanged?.Invoke(currentLives, maxLives);

        // **فتح متجر القلوب مباشرة لو انتهت القلوب**
        if (currentLives == 0)
        {
            Debug.Log("No hearts left! Show Hearts Shop.");
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowHeartsShop();
                Time.timeScale = 0f;
            }
        }
    }

    public void AddLife(int amount = 1)
    {
        currentLives += amount;
        currentLives = Mathf.Clamp(currentLives, 0, maxLives);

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

    // ================== Reset Progress ==================
    public void ResetProgress()
    {
        money = 0;
        SaveMoney();
        onMoneyChanged?.Invoke(money);

        currentLives = maxLives;
        nextLifeTime = Time.time + lifeRestoreTime;
        SaveLives();
        onLivesChanged?.Invoke(currentLives, maxLives);

        Debug.Log("Progress Reset!");
    }
}
