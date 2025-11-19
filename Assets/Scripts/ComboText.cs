using UnityEngine;
using TMPro;

/// <summary>
/// Manual combo animation without DOTween - zero allocations
/// </summary>
public class ComboText : MonoBehaviour
{
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private CanvasGroup canvasGroup;
    
    [Header("Animation Settings")]
    [SerializeField] private float popScale = 1.5f;
    [SerializeField] private float popDuration = 0.3f;
    [SerializeField] private float fadeDelay = 0.8f;
    [SerializeField] private float fadeDuration = 0.5f;
    
    private Vector3 baseScale = Vector3.one * 0.7f;
    private bool isAnimating = false;
    private float animationTimer = 0f;
    private float totalDuration;

    private void Awake()
    {
        if (comboText == null) comboText = GetComponent<TMP_Text>();
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
        totalDuration = popDuration + fadeDelay + fadeDuration;
    }

    /// <summary>
    /// Called by GameManager when a new combo occurs.
    /// </summary>
    public void ShowCombo(int combo)
    {
        if (combo <= 1)
        {
            Hide();
            return;
        }

        comboText.text = "x" + combo.ToString() + " COMBO!";
        
        // Reset animation
        isAnimating = true;
        animationTimer = 0f;
        canvasGroup.alpha = 1f;
        comboText.transform.localScale = baseScale;
    }

    public void Hide()
    {
        isAnimating = false;
        canvasGroup.alpha = 0f;
    }
    
    private void Update()
    {
        if (!isAnimating) return;
        
        animationTimer += Time.deltaTime;
        
        // Phase 1: Pop scale (0 to popDuration)
        if (animationTimer < popDuration)
        {
            float progress = animationTimer / popDuration;
            
            // Elastic-like pop effect
            float elasticScale = 1f + Mathf.Sin(progress * Mathf.PI) * (popScale - 1f);
            comboText.transform.localScale = baseScale * elasticScale;
            
            canvasGroup.alpha = 1f;
        }
        // Phase 2: Hold (popDuration to popDuration + fadeDelay)
        else if (animationTimer < popDuration + fadeDelay)
        {
            comboText.transform.localScale = baseScale;
            canvasGroup.alpha = 1f;
        }
        // Phase 3: Fade out (popDuration + fadeDelay to end)
        else if (animationTimer < totalDuration)
        {
            float fadeProgress = (animationTimer - popDuration - fadeDelay) / fadeDuration;
            canvasGroup.alpha = 1f - fadeProgress;
        }
        // Phase 4: Complete
        else
        {
            canvasGroup.alpha = 0f;
            isAnimating = false;
        }
    }
}