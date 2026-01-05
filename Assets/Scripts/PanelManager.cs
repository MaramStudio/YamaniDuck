using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private CanvasGroup characterShopPanel;
    [SerializeField] private CanvasGroup heartsShopPanel;

    private void Start()
    {
        CloseAllPanels(); // كل شيء مغلق بالبداية
    }

    // ===== فتح Panels =====
    public void ShowCharacterShop()
    {
        CloseAllPanels();
        OpenPanel(characterShopPanel);
    }

    public void ShowHeartsShop()
    {
        CloseAllPanels();
        OpenPanel(heartsShopPanel);
    }

    // ===== غلق Panels =====
    public void HidePanel(CanvasGroup panel)
    {
        if (panel != null)
        {
            panel.alpha = 0f;
            panel.interactable = false;
            panel.blocksRaycasts = false;
        }
    }

    private void OpenPanel(CanvasGroup panel)
    {
        panel.alpha = 1f;
        panel.interactable = true;
        panel.blocksRaycasts = true;
    }

    public void CloseAllPanels()
    {
        CanvasGroup[] panels = { characterShopPanel, heartsShopPanel };
        foreach (CanvasGroup p in panels)
        {
            HidePanel(p);
        }
    }

    // ===== زر الخروج =====
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game exited (في الـ Editor يظهر هذا الرسالة فقط)");
    }
}
