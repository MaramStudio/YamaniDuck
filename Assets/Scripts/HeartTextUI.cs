using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HeartTextUI : MonoBehaviour
{
    public TMP_Text heartText;
    public TMP_Text countdownText;
    public Button addButton; // يظهر عند نفاد القلوب

    void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onLivesChanged += UpdateHearts;
            GameManager.Instance.onLifeCountdown += UpdateCountdown;
        }
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onLivesChanged -= UpdateHearts;
            GameManager.Instance.onLifeCountdown -= UpdateCountdown;
        }
    }

    void Start()
    {
        UpdateHearts(GameManager.Instance.currentLives, GameManager.Instance.maxLives);
    }

    void UpdateHearts(int current, int max)
    {
        heartText.text = current.ToString();

        // لو كلها خسر
        addButton.gameObject.SetActive(current <= 0);
    }

    void UpdateCountdown(float remaining)
    {
        if (remaining <= 0)
        {
            countdownText.text = "FULL";
        }
        else
        {
            int minutes = Mathf.FloorToInt(remaining / 60);
            int seconds = Mathf.FloorToInt(remaining % 60);
            countdownText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
}
