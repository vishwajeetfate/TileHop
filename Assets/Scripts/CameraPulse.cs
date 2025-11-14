using UnityEngine;
using DG.Tweening;

/// <summary>
/// Makes the camera shake slightly in sync with the music beat.
/// Adds energy and rhythm to gameplay visuals.
/// </summary>
public class CameraPulse : MonoBehaviour
{
    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void OnEnable()
    {
        MusicManager.OnBeatEvent += Pulse;
    }

    private void OnDisable()
    {
        MusicManager.OnBeatEvent -= Pulse;
    }

    /// <summary>
    /// Tiny shake each beat — tweak parameters for stronger effects.
    /// </summary>
    private void Pulse()
    {
        transform.DOShakePosition(0.1f, 0.1f, 10, 90f, false, true);
    }
}
