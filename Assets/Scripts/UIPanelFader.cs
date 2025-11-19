using UnityEngine;

/// <summary>
/// Manual fade animation without DOTween - zero allocations
/// </summary>
public class UIPanelFader : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    
    private bool isFading = false;
    private bool isFadingIn = false;
    private float fadeTimer = 0f;
    private float fadeDuration = 0.5f;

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
        EnsureCanvasGroup();
        gameObject.SetActive(true);
        
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        
        // Start fade in animation
        isFading = true;
        isFadingIn = true;
        fadeTimer = 0f;
        fadeDuration = fadeTime;
        canvasGroup.alpha = 0f;
    }

    public void Hide(float fadeTime = 0.3f)
    {
        EnsureCanvasGroup();
        
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        
        // Start fade out animation
        isFading = true;
        isFadingIn = false;
        fadeTimer = 0f;
        fadeDuration = fadeTime;
        
        if (fadeTime <= 0f)
        {
            canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
            isFading = false;
        }
    }
    
    private void Update()
    {
        if (!isFading) return;
        
        fadeTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(fadeTimer / fadeDuration);
        
        if (isFadingIn)
        {
            // Ease Out Quad
            canvasGroup.alpha = 1f - (1f - progress) * (1f - progress);
            
            if (progress >= 1f)
            {
                canvasGroup.alpha = 1f;
                isFading = false;
            }
        }
        else
        {
            // Ease In Quad
            canvasGroup.alpha = 1f - (progress * progress);
            
            if (progress >= 1f)
            {
                canvasGroup.alpha = 0f;
                gameObject.SetActive(false);
                isFading = false;
            }
        }
    }
}