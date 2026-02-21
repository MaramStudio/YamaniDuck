using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DropdownButtonManager : MonoBehaviour
{
    [Header("Main Buttons")]
    public GameObject dropdownButton;       // الزر اللي يفتح القائمة
    public GameObject closeDropdownButton;  // زر X لإغلاق القائمة

    [Header("Option Buttons")]
    public GameObject[] optionButtons;      // كل أزرار الصور

    [Header("Fade Settings")]
    public float fadeDuration = 0.3f;       // مدة الفيد للخروج والظهور

    private void Start()
    {
        // مخفيين بالبداية
        closeDropdownButton.SetActive(false);
        foreach (var btn in optionButtons)
            btn.SetActive(false);
    }

    // ===== فتح القائمة =====
    public void OpenDropdown()
    {
        dropdownButton.SetActive(false);
        closeDropdownButton.SetActive(true);

        foreach (var btn in optionButtons)
        {
            btn.SetActive(true);
            StartCoroutine(FadeIn(btn.GetComponent<Image>(), fadeDuration));
        }
    }

    // ===== غلق القائمة =====
    public void CloseDropdown()
    {
        closeDropdownButton.SetActive(false);
        dropdownButton.SetActive(true);

        foreach (var btn in optionButtons)
        {
            StartCoroutine(FadeOutAndDisable(btn.GetComponent<Image>(), fadeDuration));
        }
    }

    // ===== التلاشي =====
    private IEnumerator FadeIn(Image img, float duration)
    {
        Color c = img.color;
        c.a = 0f;
        img.color = c;

        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0, 1, t / duration);
            img.color = c;
            yield return null;
        }
        c.a = 1;
        img.color = c;
    }

    // ===== التلاشي للخروج + إلغاء التفعيل =====
    private IEnumerator FadeOutAndDisable(Image img, float duration)
    {
        Color c = img.color;
        c.a = 1f;
        img.color = c;

        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(1, 0, t / duration);
            img.color = c;
            yield return null;
        }
        c.a = 0;
        img.color = c;

        img.gameObject.SetActive(false);
    }
}
