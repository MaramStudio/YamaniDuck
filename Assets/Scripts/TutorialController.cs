using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class TutorialController : MonoBehaviour
{
    [Header("Slides")]
    public GameObject[] slides;

    [Header("Fade Group")]
    public CanvasGroup fadeGroup;
    public float fadeDuration = 0.3f;

    [Header("Next Button")]
    public Button nextButton;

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
    }

    public void OnNextButton()
    {
        if (isTransitioning) return;

        currentIndex++;

        if (currentIndex >= slides.Length)
        {
            FinishTutorial();
        }
        else
        {
            StartCoroutine(FadeTransition(currentIndex));
        }
    }

    IEnumerator FadeTransition(int nextIndex)
    {
        isTransitioning = true;

        // Fade Out
        yield return StartCoroutine(Fade(1f, 0f));

        ShowSlide(nextIndex);

        // Fade In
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
