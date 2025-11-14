using UnityEngine;
using TMPro;
using DG.Tweening;

/// <summary>
/// Controls the animated combo text effect.
/// </summary>
public class ComboText : MonoBehaviour
{
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (comboText == null) comboText = GetComponent<TMP_Text>();
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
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

        // Cancel existing animations
        DOTween.Kill(comboText.transform);

        // Reset visuals
        canvasGroup.alpha = 1f;
        comboText.transform.localScale = Vector3.one * 0.7f;

        // Animate: pop + fade
        comboText.transform.DOPunchScale(Vector3.one * 0.5f, 0.3f, 5, 1f);
        canvasGroup.DOFade(0f, 0.5f).SetDelay(0.8f);
    }

    public void Hide()
    {
        canvasGroup.DOFade(0f, 0.2f);
    }
}
