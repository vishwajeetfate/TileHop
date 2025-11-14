using UnityEngine;
using TMPro;
using DG.Tweening;

/// <summary>
/// Adds a rhythmic pulse animation to UI elements based on MusicManager beats.
/// Works great for score text, diamond count, etc.
/// </summary>
public class BeatPulseUI : MonoBehaviour
{
    private Vector3 originalScale;
    private TextMeshProUGUI tmp;

    private void Awake()
    {
        originalScale = transform.localScale;
        tmp = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        // Subscribe to beat events from MusicManager
        MusicManager.OnBeatEvent += Pulse;
    }

    private void OnDisable()
    {
        // Unsubscribe when disabled to prevent errors
        MusicManager.OnBeatEvent -= Pulse;
    }

    /// <summary>
    /// Pulse effect triggered on every beat.
    /// </summary>
    private void Pulse()
    {
        transform.DOKill(); // Cancel any ongoing tweens
        transform.localScale = originalScale;

        // Quick scale up and back down
        transform.DOScale(originalScale * 1.1f, 0.1f).SetLoops(2, LoopType.Yoyo);

        // Optional color flash (white → cyan → white)
        if (tmp != null)
            tmp.DOColor(Color.white, 0.2f).From(Color.cyan);
    }
}
