using System;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField, Range(60f, 200f)] private float bpm = 120f;
    [SerializeField, Range(-0.5f, 0.5f)] private float beatOffset = 0f;

    [Header("Beat Detection")]
    [SerializeField] private bool enableFFTDetection = false; // DISABLED by default for performance
    [SerializeField, Range(0.01f, 0.2f)] private float energyThreshold = 0.05f;
    [SerializeField, Range(10, 60)] private int bassSampleCount = 30; // REDUCED from 60
    [SerializeField, Range(0.05f, 1.0f)] private float minTimeBetweenBeats = 0.3f;

    [Header("Spawn Settings")]
    [SerializeField] private bool spawnOnEveryBeat = true;
    [SerializeField, Range(1, 8)] private int spawnEveryNBeats = 1;
    [SerializeField, Range(0f, 1f)] private float spawnLeadTime = 0.2f;
    
    [Header("Performance")]
    [SerializeField] private int fftUpdateRate = 3; // Update FFT every N frames

    // Internal timing
    private float secPerBeat;
    private double dspSongTime;
    private float songPosition;
    private float songPositionInBeats;
    private int lastBeat = -1;
    private float lastEnergy = 0f;
    private float lastFFTBeatTime = 0f;
    private float[] spectrum = new float[256]; // REDUCED from 1024
    
    // OPTIMIZATION: Frame skipping for FFT
    private int frameCount = 0;

    // Events
    public static event Action OnBeatEvent;
    public static event Action OnHalfBeatEvent;

    public static MusicManager instance;
    public bool IsPlaying => musicSource != null && musicSource.isPlaying;
    public float SongPositionInBeats => songPositionInBeats;
    public float BPM => bpm;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (musicSource == null)
        {
            Debug.LogError("MusicManager: AudioSource is not assigned!");
            return;
        }
        secPerBeat = 60f / bpm;
    }

    public void StartMusic()
    {
        if (musicSource != null && !musicSource.isPlaying)
        {
            dspSongTime = AudioSettings.dspTime;
            lastBeat = -1;
            lastEnergy = 0f;
            lastFFTBeatTime = 0f;
            frameCount = 0;
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
            musicSource.Stop();
    }

    private void Update()
    {
        if (musicSource == null || !musicSource.isPlaying)
            return;

        // --- BPM-based tracking (lightweight) ---
        songPosition = (float)(AudioSettings.dspTime - dspSongTime) - beatOffset;
        songPositionInBeats = songPosition / secPerBeat;

        int currentBeat = Mathf.FloorToInt(songPositionInBeats);
        if (currentBeat > lastBeat)
        {
            lastBeat = currentBeat;
            OnBeatEvent?.Invoke();

            if (spawnOnEveryBeat && currentBeat % spawnEveryNBeats == 0)
                ScheduleSpawn(spawnLeadTime);
        }

        // Optional half-beat event
        float beatProgress = songPositionInBeats - currentBeat;
        if (beatProgress >= 0.5f && beatProgress < 0.5f + (Time.deltaTime / secPerBeat))
            OnHalfBeatEvent?.Invoke();

        // --- OPTIMIZED FFT beat detection ---
        if (enableFFTDetection)
        {
            frameCount++;
            
            // OPTIMIZATION: Only update FFT every N frames
            if (frameCount >= fftUpdateRate)
            {
                frameCount = 0;
                ProcessFFTBeat();
            }
        }
    }
    
    // OPTIMIZATION: Separate FFT processing to reduce Update() size
    private void ProcessFFTBeat()
    {
        musicSource.GetSpectrumData(spectrum, 0, FFTWindow.BlackmanHarris);

        float energy = 0f;
        
        // OPTIMIZATION: Use smaller sample count
        int sampleCount = Mathf.Min(bassSampleCount, spectrum.Length);
        for (int i = 0; i < sampleCount; i++)
            energy += spectrum[i];

        if (energy > lastEnergy + energyThreshold &&
            Time.time - lastFFTBeatTime > minTimeBetweenBeats)
        {
            lastFFTBeatTime = Time.time;
            OnBeatEvent?.Invoke();
            ScheduleSpawn(spawnLeadTime * 0.8f);
        }

        lastEnergy = Mathf.Lerp(lastEnergy, energy, 0.5f);
    }

    private void ScheduleSpawn(float delay)
    {
        if (GameManager.instance != null && GameManager.instance.CanSpawnBlocks)
            GameManager.instance.Invoke(nameof(GameManager.SpawnBlock), delay);
    }

    public bool IsNearBeat(float tolerance = 0.1f)
    {
        float beatProgress = songPositionInBeats - Mathf.Floor(songPositionInBeats);
        return beatProgress < tolerance || beatProgress > (1f - tolerance);
    }
}