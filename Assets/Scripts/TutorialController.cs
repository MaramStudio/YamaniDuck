using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TutorialController : MonoBehaviour
{
    [Header("Slides")]
    public GameObject[] slides;

    [Header("Fade")]
    public CanvasGroup fadeGroup;
    public float fadeDuration = 0.3f;

    [Header("Buttons")]
    public Button nextButton;
    public Button saveButton;   // زر الحفظ داخل Slide_2

    [Header("Name Input (Slide_2)")]
    public TMP_InputField nameInput;

    [Header("Next Scene")]
    public string nextSceneName = "Start";

    private int currentIndex = 0;
    private bool isTransitioning = false;

    void Start()
    {
        ShowSlide(0);
    }

    void ShowSlide(int index)
    {
        for (int i = 0; i < slides.Length; i++)
            slides[i].SetActive(i == index);

        // زر Next يختفي في سلايد الاسم
        if (nextButton != null)
            nextButton.gameObject.SetActive(index != 2);
    }

    // زر Next العادي
    public void OnNextButton()
    {
        if (isTransitioning) return;

        currentIndex++;

        if (currentIndex >= slides.Length)
            FinishTutorial();
        else
            StartCoroutine(FadeTransition(currentIndex));
    }

    // زر Save داخل Slide_2
    public void OnSaveName()
    {
        if (isTransitioning) return;

        if (string.IsNullOrWhiteSpace(nameInput.text))
            return; // ما نسوي شي لو فاضي

        PlayerPrefs.SetString("PlayerName", nameInput.text);
        PlayerPrefs.Save();

        currentIndex = 3; // ننتقل للسلايد اللي بعده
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
        PlayerPrefs.SetInt("TutorialShown", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(nextSceneName);
    }
}
