using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class TutorialController : MonoBehaviour
{
    [Header("Slides")]
    public GameObject[] slides;

    [Header("Button")]
    public Button nextButton;
    public TMP_Text nextButtonText;

    [Header("Next Scene")]
    public string nextSceneName = "Start"; // اسم السين اللي بعدها

    private int currentIndex = 0;

    void Start()
    {
        ShowSlide(0);
    }

    void ShowSlide(int index)
    {
        for (int i = 0; i < slides.Length; i++)
            slides[i].SetActive(i == index);

        nextButtonText.text =
            (index == slides.Length - 1) ? "Start" : "Next";
    }

    public void OnNextButton()
    {
        Debug.Log("Next button pressed"); // للتأكد
        currentIndex++;

        if (currentIndex >= slides.Length)
        {
            FinishTutorial();
        }
        else
        {
            ShowSlide(currentIndex);
        }
    }


    void FinishTutorial()
    {
        PlayerPrefs.SetInt("TutorialShown", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Start");
    }

}
