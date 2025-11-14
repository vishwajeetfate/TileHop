using UnityEngine;
using DG.Tweening;

public class UIPanelFader : MonoBehaviour
{
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        EnsureCanvasGroup();
    }

    private void EnsureCanvasGroup()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    public void Show(float fadeTime = 0.5f)
    {
        EnsureCanvasGroup(); // <--- added
        gameObject.SetActive(true);
        canvasGroup.alpha = 0f;
        canvasGroup.DOFade(1f, fadeTime).SetEase(Ease.OutQuad);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide(float fadeTime = 0.3f)
    {
        EnsureCanvasGroup(); // <--- added
        canvasGroup.DOFade(0f, fadeTime)
            .SetEase(Ease.InQuad)
            .OnComplete(() => gameObject.SetActive(false));

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
