using UnityEngine;
using DG.Tweening;

/// <summary>
/// Pulses background color on each beat.
/// Brightness increases with combo count.
/// </summary>
public class BeatGlowBackground : MonoBehaviour
{
    [SerializeField] private Color baseColor = Color.blue;
    [SerializeField] private Color comboColor = Color.magenta;
    [SerializeField] private Renderer backgroundRenderer;

    private Material bgMaterial;

    private void Start()
    {
        if (backgroundRenderer == null)
            backgroundRenderer = GetComponent<Renderer>();

        bgMaterial = backgroundRenderer.material;
        bgMaterial.color = baseColor;

        MusicManager.OnBeatEvent += OnBeat;
    }

    private void OnDestroy()
    {
        MusicManager.OnBeatEvent -= OnBeat;
    }

    private void OnBeat()
    {
        int combo = GameManager.instance.CurrentCombo;

        Color targetColor = Color.Lerp(baseColor, comboColor, Mathf.Clamp01(combo / 5f));

        bgMaterial.DOColor(targetColor, 0.1f)
            .OnComplete(() => bgMaterial.DOColor(baseColor, 0.5f));
    }
}
