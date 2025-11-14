using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource; // For sound effects
    
    [Header("Sound Effects")]
    [SerializeField] private AudioClip blockHitSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip diamondCollectSound;
    
    [Header("Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 1f;
    
    public static SoundManager instance;
    
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
    
    private void Start()
    {
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }
        sfxSource.volume = sfxVolume;
    }
    
    public void PlayBlockHitSound()
    {
        if (blockHitSound != null)
        {
            sfxSource.PlayOneShot(blockHitSound, sfxVolume);
        }
    }
    
    public void PlayGameOverSound()
    {
        if (gameOverSound != null)
        {
            sfxSource.PlayOneShot(gameOverSound, sfxVolume);
        }
    }
    
    public void PlayButtonClickSound()
    {
        if (buttonClickSound != null)
        {
            sfxSource.PlayOneShot(buttonClickSound, sfxVolume);
        }
    }
    
    public void PlayDiamondCollectSound()
    {
        if (diamondCollectSound != null)
        {
            sfxSource.PlayOneShot(diamondCollectSound, sfxVolume);
        }
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
}
