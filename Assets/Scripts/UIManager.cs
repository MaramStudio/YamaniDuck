using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panels")]
    public GameObject heartsShopPanel;
    public CanvasGroup heartsShopCanvas;

    [Header("Not Enough Money Panel")]
    public GameObject notEnoughMoneyPanel;
    public CanvasGroup notEnoughMoneyCanvas;

    [Header("Pause Panel")]
    public GameObject pausePanel;
    public CanvasGroup pauseCanvas;
    public string sceneName;

    [Header("Settings")]
    public string scene;
    public float fadeDuration = 0.4f;

    [Header("References")]
    public MoneyUI moneyUI;                       // أضف هذا
    public HeartsShopItem[] shopItems;            // وأضف هذا

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (heartsShopPanel != null)
            heartsShopPanel.SetActive(false);
        if (notEnoughMoneyPanel != null)
            notEnoughMoneyPanel.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    // ================= Hearts Shop =================
    public void ShowHeartsShop()
    {
        if (heartsShopPanel == null) return;

        // تحديث النصوص قبل الظهور
        if (moneyUI != null) moneyUI.RefreshMoney();

        heartsShopPanel.SetActive(true);
        Time.timeScale = 0f;

        // تحديث أزرار الشراء حسب المال الحالي
        if (shopItems != null)
        {
            foreach (var item in shopItems)
            {
                if (item != null)
                    item.UpdateState();
            }
        }

        StartCoroutine(FadeIn(heartsShopCanvas));
    }

    public void HideHeartsShop()
    {
        if (heartsShopPanel == null) return;
        heartsShopPanel.SetActive(false);
    }

    public void CloseShop()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    // ================= Not Enough Money =================
    public void ShowNotEnoughMoney()
    {
        if (notEnoughMoneyPanel == null) return;

        notEnoughMoneyPanel.SetActive(true);
        StartCoroutine(FadeIn(notEnoughMoneyCanvas));
    }

    public void CloseNotEnoughMoney()
    {
        if (notEnoughMoneyPanel != null)
            notEnoughMoneyPanel.SetActive(false);
    }

    // ================= Pause =================
    public void ShowPause()
    {
        if (pausePanel == null) return;

        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        StartCoroutine(FadeIn(pauseCanvas));
    }

    public void HidePause()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    // ================= Fade =================
    IEnumerator FadeIn(CanvasGroup canvas)
    {
        float t = 0f;
        canvas.alpha = 0;
        canvas.interactable = false;
        canvas.blocksRaycasts = false;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            canvas.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            yield return null;
        }

        canvas.alpha = 1;
        canvas.interactable = true;
        canvas.blocksRaycasts = true;
    }
}
