using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TutorialController : MonoBehaviour
{
    [Header("Tutorial ID")]
    [Tooltip("اسم فريد لكل Tutorial (مثال: MainMenu, Gameplay, Settings)")]
    public string tutorialId = "MainMenu";

    [Header("Debug / Inspector")]
    [Tooltip("إذا مشيك عليه، يعيد التوتوريال مرة واحدة ثم يطفي نفسه")]
    public bool resetTutorialInInspector = false;

    [Header("Slides")]
    public GameObject[] slides;

    [Header("Fade")]
    public CanvasGroup fadeGroup;
    public float fadeDuration = 0.3f;

    [Header("Buttons")]
    public Button nextButton;
    public Button saveButton;

    [Header("Name Input (Optional)")]
    public TMP_InputField nameInput;

    [Header("Next Scene")]
    public string nextSceneName = "Start";

    private int currentIndex = 0;
    private bool isTransitioning = false;

    void Start()
    {
        string key = "TutorialShown_" + tutorialId;

        // 🔁 Reset من Inspector (مرة واحدة فقط)
        if (resetTutorialInInspector)
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();

            resetTutorialInInspector = false;

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        // ✅ لو التوتوريال اشتغل من قبل → انتقل مباشرة
        if (PlayerPrefs.GetInt(key, 0) == 1)
        {
            SceneManager.LoadScene(nextSceneName);
            return;
        }

        ShowSlide(0);
    }

    void ShowSlide(int index)
    {
        for (int i = 0; i < slides.Length; i++)
            slides[i].SetActive(i == index);
    }

    // زر Next
    public void OnNextButton()
    {
        if (isTransitioning) return;

        currentIndex++;

        if (currentIndex >= slides.Length)
            FinishTutorial();
        else
            StartCoroutine(FadeTransition(currentIndex));
    }

    // زر Save
    public void OnSaveName()
    {
        if (isTransitioning) return;

        if (nameInput != null)
        {
            PlayerPrefs.SetString("PlayerName", nameInput.text);
            PlayerPrefs.Save();
        }

        currentIndex++; // ✅ بدل رقم ثابت

        if (currentIndex >= slides.Length)
            FinishTutorial();
        else
            StartCoroutine(FadeTransition(currentIndex));
    }

    IEnumerator FadeTransition(int nextIndex)
    {
        isTransitioning = true;

        yield return StartCoroutine(Fade(1f, 0f));
        ShowSlide(nextIndex);
        yield return StartCoroutine(Fade(0f, 1f));

        isTransitioning = false;
    }

    IEnumerator Fade(float from, float to)
    {
        float time = 0f;

        while (time < fadeDuration)
        {
            fadeGroup.alpha = Mathf.Lerp(from, to, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }

        fadeGroup.alpha = to;
    }

    void FinishTutorial()
    {
        string key = "TutorialShown_" + tutorialId;

        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(nextSceneName);
    }
}
