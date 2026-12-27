using UnityEngine;

public class SoundEffects : MonoBehaviour
{
    private static SoundEffects _instance;
    public static SoundEffects Instance
    {
        get
        {
            if (_instance == null) _instance = Object.FindAnyObjectByType<SoundEffects>();
            return _instance;
        }
    }

    private AudioSource audioSource;
    private AudioSource musicAudioSource;
    private AudioClip catchClip;
    private AudioClip launchClip;
    private AudioClip nearMissClip;
    private AudioClip missClip;
    private AudioClip clickClip;
    private AudioClip milestoneClip;
    private AudioClip wheelTickClip;
    private AudioClip wheelWinClip;
    private AudioClip coinCollectClip;

    private AudioClip musicDefaultClip;
    private AudioClip musicArcadeClip;
    private AudioClip musicSynthClip;
    public string currentTrackId = "";

    public bool sfxEnabled = true;
    public float masterVolume = 0.85f;

    private const string PREF_SFX = "GlowOrbit_SFX";
    private const string PREF_VOL = "GlowOrbit_MasterVolume";

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        sfxEnabled = PlayerPrefs.GetInt(PREF_SFX, 1) == 1;
        masterVolume = PlayerPrefs.GetFloat(PREF_VOL, 0.85f);

        AudioSource[] sources = gameObject.GetComponents<AudioSource>();
        if (sources.Length > 0) audioSource = sources[0];
        else audioSource = gameObject.AddComponent<AudioSource>();

        if (sources.Length > 1) musicAudioSource = sources[1];
        else musicAudioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound
        audioSource.volume = masterVolume;

        musicAudioSource.playOnAwake = false;
        musicAudioSource.spatialBlend = 0f;
        musicAudioSource.loop = true;
        musicAudioSource.volume = masterVolume * 0.45f;

        catchClip = GenerateCatchClip();
        launchClip = GenerateLaunchClip();
        nearMissClip = GenerateNearMissClip();
        missClip = GenerateMissClip();
        clickClip = GenerateClickClip();
        milestoneClip = GenerateMilestoneClip();
        wheelTickClip = GenerateWheelTickClip();
        wheelWinClip = GenerateWheelWinClip();
        coinCollectClip = GenerateCoinCollectClip();

        musicDefaultClip = GenerateMusicDefaultClip();
        musicArcadeClip = GenerateMusicArcadeClip();
        musicSynthClip = GenerateMusicSynthClip();
    }

    public void SetSFXEnabled(bool enabled)
    {
        sfxEnabled = enabled;
        PlayerPrefs.SetInt(PREF_SFX, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        if (audioSource != null)
        {
            audioSource.volume = masterVolume;
        }
        if (musicAudioSource != null)
        {
            musicAudioSource.volume = masterVolume * 0.45f;
        }
        PlayerPrefs.SetFloat(PREF_VOL, masterVolume);
        PlayerPrefs.Save();
    }

    public void PlayMusicTrack(string trackId)
    {
        if (string.IsNullOrEmpty(trackId)) trackId = "default";
        if (currentTrackId == trackId && musicAudioSource != null && musicAudioSource.isPlaying) return;

        currentTrackId = trackId;
        AudioClip clip = GetMusicClip(trackId);
        if (musicAudioSource != null && clip != null)
        {
            musicAudioSource.clip = clip;
            musicAudioSource.loop = true;
            musicAudioSource.volume = masterVolume * 0.45f;
            musicAudioSource.Play();
        }
    }

    public void PreviewMusicTrack(string trackId)
    {
        if (string.IsNullOrEmpty(trackId)) trackId = "default";
        currentTrackId = trackId;
        AudioClip clip = GetMusicClip(trackId);
        if (musicAudioSource != null && clip != null)
        {
            musicAudioSource.clip = clip;
            musicAudioSource.loop = true;
            musicAudioSource.volume = masterVolume * 0.50f;
            musicAudioSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicAudioSource != null)
        {
            musicAudioSource.Stop();
        }
    }

    public AudioClip GetMusicClip(string trackId)
    {
        switch (trackId)
        {
            case "arcade": return musicArcadeClip;
            case "synth": return musicSynthClip;
            case "default":
            default: return musicDefaultClip;
        }
    }

    public void PlayCatch(int score = 0)
    {
        if (!sfxEnabled) return;
        if (audioSource != null && catchClip != null)
        {
            // Subtle pitch increase across catches for satisfying musical progression
            float pitch = 1.0f + Mathf.Min((score % 8) * 0.04f, 0.4f);
            audioSource.pitch = pitch;
            audioSource.PlayOneShot(catchClip, 0.85f);
        }
    }

    public void PlayLaunch()
    {
        if (!sfxEnabled) return;
        if (audioSource != null && launchClip != null)
        {
            audioSource.pitch = Random.Range(0.96f, 1.04f);
            audioSource.PlayOneShot(launchClip, 0.75f);
        }
    }

    public void PlayNearMiss()
    {
        if (!sfxEnabled) return;
        if (audioSource != null && nearMissClip != null)
        {
            audioSource.pitch = Random.Range(0.98f, 1.02f);
            audioSource.PlayOneShot(nearMissClip, 0.55f);
        }
    }

    public void PlayMiss()
    {
        if (!sfxEnabled) return;
        if (audioSource != null && missClip != null)
        {
            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(missClip, 0.7f);
        }
    }

    public void PlayUIClick()
    {
        if (!sfxEnabled) return;
        if (audioSource != null && clickClip != null)
        {
            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(clickClip, 0.5f);
        }
    }

    public void PlayWheelTick(float pitch = 1.0f)
    {
        if (!sfxEnabled) return;
        if (audioSource != null && wheelTickClip != null)
        {
            audioSource.pitch = pitch;
            audioSource.PlayOneShot(wheelTickClip, 0.45f);
        }
    }

    public void PlayWheelWin()
    {
        if (!sfxEnabled) return;
        if (audioSource != null && wheelWinClip != null)
        {
            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(wheelWinClip, 0.85f);
        }
    }

    public void PlayCoinCollect()
    {
        if (!sfxEnabled) return;
        if (audioSource != null && coinCollectClip != null)
        {
            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(coinCollectClip, 0.75f);
        }
    }

    private AudioClip GenerateCatchClip()
    {
        int sampleRate = 44100;
        float duration = 0.16f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // Rich 8-bit style chime (fundamental A5 + perfect fifth E6 + octave harmonic A6)
        float freq1 = 880f;   // A5
        float freq2 = 1320f;  // E6
        float freq3 = 1760f;  // A6
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 20f);
            float wave = 0.5f * Mathf.Sin(2f * Mathf.PI * freq1 * t) + 
                         0.35f * Mathf.Sin(2f * Mathf.PI * freq2 * t) +
                         0.15f * Mathf.Sin(2f * Mathf.PI * freq3 * t);
            samples[i] = wave * envelope;
        }

        AudioClip clip = AudioClip.Create("CatchChime", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateLaunchClip()
    {
        int sampleRate = 44100;
        float duration = 0.08f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // Snappy upward laser pulse (340Hz -> 960Hz) with fast decay
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 36f);
            float currentFreq = Mathf.Lerp(340f, 960f, Mathf.Pow(t / duration, 0.6f));
            float wave = 0.7f * Mathf.Sin(2f * Mathf.PI * currentFreq * t) + 
                         0.3f * Mathf.Sin(4f * Mathf.PI * currentFreq * t);
            samples[i] = wave * envelope * 0.75f;
        }

        AudioClip clip = AudioClip.Create("LaunchSound", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateNearMissClip()
    {
        int sampleRate = 44100;
        float duration = 0.12f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // Soft airy graze / harmonic whistle
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Sin(Mathf.PI * (t / duration)) * Mathf.Exp(-t * 14f);
            float currentFreq = Mathf.Lerp(620f, 440f, t / duration);
            float wave = 0.65f * Mathf.Sin(2f * Mathf.PI * currentFreq * t) + 
                         0.35f * Mathf.Sin(3f * Mathf.PI * currentFreq * t);
            samples[i] = wave * envelope * 0.5f;
        }

        AudioClip clip = AudioClip.Create("NearMissSound", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateMissClip()
    {
        int sampleRate = 44100;
        float duration = 0.24f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // Soft downward audio cue
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 12f);
            float currentFreq = Mathf.Lerp(280f, 130f, t / duration);
            float wave = Mathf.Sin(2f * Mathf.PI * currentFreq * t);
            samples[i] = wave * envelope * 0.65f;
        }

        AudioClip clip = AudioClip.Create("MissSound", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateClickClip()
    {
        int sampleRate = 44100;
        float duration = 0.05f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // Crisp high-frequency tech click
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 80f);
            float wave = Mathf.Sin(2f * Mathf.PI * 1800f * t);
            samples[i] = wave * envelope * 0.5f;
        }

        AudioClip clip = AudioClip.Create("ClickSound", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    public void PlayMilestoneReward()
    {
        if (!sfxEnabled) return;
        if (audioSource != null && milestoneClip != null)
        {
            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(milestoneClip, 0.80f);
        }
    }

    private AudioClip GenerateMilestoneClip()
    {
        int sampleRate = 44100;
        float duration = 0.42f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // 3-note ascending checkpoint sequence:
        // Note 1: F#5 (739.99 Hz)  0.00s - 0.08s (quick upbeat)
        // Note 2: B5  (987.77 Hz)  0.08s - 0.16s (step upward)
        // Note 3: E6  (1318.51 Hz) + B6 (1975.53 Hz) 0.16s - 0.42s (bright confirmation bell with shimmering tail)

        float t1 = 0.08f;
        float t2 = 0.16f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float sample = 0f;

            if (t < t1)
            {
                // Note 1: 740 Hz
                float noteT = t;
                float env = Mathf.Sin(Mathf.Clamp01(noteT / 0.015f) * Mathf.PI * 0.5f) * Mathf.Exp(-noteT * 18f);
                float wave = 0.65f * Mathf.Sin(2f * Mathf.PI * 739.99f * t) +
                             0.25f * Mathf.Sin(4f * Mathf.PI * 739.99f * t);
                sample = wave * env;
            }
            else if (t < t2)
            {
                // Note 2: 988 Hz
                float noteT = t - t1;
                float env = Mathf.Sin(Mathf.Clamp01(noteT / 0.015f) * Mathf.PI * 0.5f) * Mathf.Exp(-noteT * 18f);
                float wave = 0.65f * Mathf.Sin(2f * Mathf.PI * 987.77f * t) +
                             0.25f * Mathf.Sin(4f * Mathf.PI * 987.77f * t);
                sample = wave * env;
            }
            else
            {
                // Note 3: 1318.5 Hz (E6) fundamental + 1975.5 Hz (B6) fifth harmonic confirmation chime
                float noteT = t - t2;
                float env = Mathf.Sin(Mathf.Clamp01(noteT / 0.012f) * Mathf.PI * 0.5f) * Mathf.Exp(-noteT * 8.5f);
                float wave = 0.55f * Mathf.Sin(2f * Mathf.PI * 1318.51f * t) +
                             0.30f * Mathf.Sin(2f * Mathf.PI * 1975.53f * t) +
                             0.15f * Mathf.Sin(2f * Mathf.PI * 2637.02f * t); // Octave overtone
                sample = wave * env;
            }

            samples[i] = sample * 0.75f;
        }

        AudioClip clip = AudioClip.Create("DistanceMilestoneCheckpoint", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateMusicDefaultClip()
    {
        int sampleRate = 22050;
        float duration = 4.0f; // 4 second seamless loop
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // Ambient sub-bass pulsing root and ethereal atmospheric sine drone
        // Notes: A1 (55Hz), E2 (82.5Hz), A2 (110Hz), E3 (165Hz)
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            // Pulsing LFO at 0.5 Hz (2 full pulses in 4 seconds)
            float lfo = 0.5f + 0.5f * Mathf.Cos(2f * Mathf.PI * 0.5f * t);

            // Sub drone (55 Hz)
            float sub = Mathf.Sin(2f * Mathf.PI * 55f * t);
            // Fifth harmonic (82.5 Hz)
            float fifth = 0.35f * Mathf.Sin(2f * Mathf.PI * 82.5f * t);
            // High shimmer octave (220 Hz & 330 Hz)
            float shimmer = 0.15f * Mathf.Sin(2f * Mathf.PI * 220f * t) +
                            0.08f * Mathf.Sin(2f * Mathf.PI * 330f * t);

            samples[i] = (sub * 0.6f + fifth + shimmer) * (0.6f + 0.4f * lfo) * 0.4f;
        }

        AudioClip clip = AudioClip.Create("MusicDefault", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateMusicArcadeClip()
    {
        int sampleRate = 22050;
        float duration = 4.0f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // 8-bit upbeat chiptune loop (120 BPM = 8 beats in 4 sec = 16 8th-notes, 0.25s per note)
        // Arpeggiated sequence (A minor: A3, C4, E4, G4, A4, G4, E4, C4, D4, F4, A4, F4, E4, G4, B4, G4)
        float[] notes = new float[] {
            220f, 261.63f, 329.63f, 392f, 440f, 392f, 329.63f, 261.63f,
            293.66f, 349.23f, 440f, 349.23f, 329.63f, 392f, 493.88f, 392f
        };

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            int stepIndex = Mathf.Clamp((int)(t / 0.25f), 0, 15);
            float noteFreq = notes[stepIndex];
            float stepT = t % 0.25f;

            // Square wave generator with snappy decay
            float phase = (t * noteFreq) % 1.0f;
            float sqr = (phase < 0.5f) ? 0.6f : -0.6f;
            float noteEnv = Mathf.Exp(-stepT * 12f);

            // Bass pulse on quarter notes (every 0.5s)
            float bassT = t % 0.5f;
            float bassFreq = (t < 2.0f) ? 110f : 146.83f;
            float bassWave = Mathf.Sin(2f * Mathf.PI * bassFreq * t);
            float bassEnv = Mathf.Exp(-bassT * 8f);

            // Percussive noise tick on 8th notes
            float noise = (Mathf.Repeat(t * 1337f, 1f) > 0.5f ? 0.2f : -0.2f) * Mathf.Exp(-stepT * 45f);

            samples[i] = (sqr * noteEnv * 0.4f + bassWave * bassEnv * 0.45f + noise * 0.15f) * 0.45f;
        }

        AudioClip clip = AudioClip.Create("MusicArcade", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateMusicSynthClip()
    {
        int sampleRate = 22050;
        float duration = 4.0f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // Dark synthwave: driving 16th-note bassline with filtered sweep pad
        // Root chords: Am (0-2s) -> F (2-4s)
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float rootFreq = (t < 2.0f) ? 55f : 43.65f; // A1 -> F1

            // 16th note pulse (0.125s)
            float stepT = t % 0.125f;
            float bassSaw = (Mathf.Repeat(t * rootFreq * 2f, 1f) * 2f - 1f); // Sawtooth
            float bassEnv = Mathf.Exp(-stepT * 14f);

            // Detuned stereo/chorus pads (saw/triangle blend)
            float padFreq1 = (t < 2.0f) ? 220f : 174.61f;
            float padFreq2 = padFreq1 * 1.004f; // Detune chorus
            float pad1 = Mathf.Sin(2f * Mathf.PI * padFreq1 * t);
            float pad2 = Mathf.Sin(2f * Mathf.PI * padFreq2 * t);
            float padEnv = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 0.25f * t);

            samples[i] = (bassSaw * bassEnv * 0.5f + (pad1 + pad2) * 0.25f * padEnv) * 0.45f;
        }

        AudioClip clip = AudioClip.Create("MusicSynth", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateWheelTickClip()
    {
        int sampleRate = 44100;
        float duration = 0.035f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float freq = Mathf.Lerp(800f, 250f, t / duration);
            float env = Mathf.Exp(-t * 110f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env;
        }

        AudioClip clip = AudioClip.Create("WheelTick", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateWheelWinClip()
    {
        int sampleRate = 44100;
        float duration = 0.65f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        // 4-note ascending fanfare: C5 (523Hz), E5 (659Hz), G5 (784Hz), C6 (1046Hz)
        float[] notes = new float[] { 523.25f, 659.25f, 783.99f, 1046.50f };
        float noteDur = 0.13f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            int noteIndex = Mathf.Min((int)(t / noteDur), notes.Length - 1);
            float noteT = t - (noteIndex * noteDur);
            float freq = notes[noteIndex];
            float env = (noteIndex == notes.Length - 1) ? Mathf.Exp(-noteT * 3.5f) : Mathf.Exp(-noteT * 9f);
            float harmonic = Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.25f;
            samples[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) + harmonic) * env * 0.7f;
        }

        AudioClip clip = AudioClip.Create("WheelWin", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip GenerateCoinCollectClip()
    {
        int sampleRate = 44100;
        float duration = 0.26f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float freq1 = 1568f; // G6
            float freq2 = 2093f; // C7
            float env = Mathf.Exp(-t * 14f);
            samples[i] = (Mathf.Sin(2f * Mathf.PI * freq1 * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * freq2 * t) * 0.4f) * env * 0.8f;
        }

        AudioClip clip = AudioClip.Create("CoinCollect", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
