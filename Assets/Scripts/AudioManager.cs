using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioDistortionFilter musicDistortion;
    [Range(0.1f, 1f)] public float distortionVolumeScale = 0.35f;

    [Header("Clips")]
    public AudioClip musicClip;
    public AudioClip clickClip;
    public AudioClip shootClip;
    public AudioClip impactClip;
    public AudioClip deathClip;

    private const string MusicVolKey = "MusicVolume";
    private const string SfxVolKey = "SfxVolume";
    private const string MusicOnKey = "MusicOn";
    private const string SfxOnKey = "SfxOn";

    public float MusicVolume { get; private set; } = 0.6f;
    public float SfxVolume { get; private set; } = 0.8f;
    public bool MusicOn { get; private set; } = true;
    public bool SfxOn { get; private set; } = true;

    private Coroutine distortionRoutine;
    private bool isDistorted;

    private void Awake()
    {
        Instance = this;
        LoadSettings();

        musicDistortion.enabled = false;
        musicSource.loop = true;
        musicSource.clip = musicClip;
        ApplyVolumes();
        if (!musicSource.isPlaying)
            musicSource.Play();
    }

    public void LoadSettings()
    {
        MusicVolume = PlayerPrefs.GetFloat(MusicVolKey, 0.6f);
        SfxVolume = PlayerPrefs.GetFloat(SfxVolKey, 0.8f);
        MusicOn = PlayerPrefs.GetInt(MusicOnKey, 1) == 1;
        SfxOn = PlayerPrefs.GetInt(SfxOnKey, 1) == 1;
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolKey, MusicVolume);
        ApplyVolumes();
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolKey, SfxVolume);
        ApplyVolumes();
    }

    public void SetMusicOn(bool isOn)
    {
        MusicOn = isOn;
        PlayerPrefs.SetInt(MusicOnKey, isOn ? 1 : 0);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    public void SetSfxOn(bool isOn)
    {
        SfxOn = isOn;
        PlayerPrefs.SetInt(SfxOnKey, isOn ? 1 : 0);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    private void ApplyVolumes()
    {
        musicSource.volume = MusicOn ? MusicVolume * (isDistorted ? distortionVolumeScale : 1f) : 0f;
        musicSource.mute = !MusicOn;
        sfxSource.volume = SfxOn ? SfxVolume : 0f;
        sfxSource.mute = !SfxOn;
    }

    public void PlayClick() => PlaySfx(clickClip);
    public void PlayShoot() => PlaySfx(shootClip);
    public void PlayImpact() => PlaySfx(impactClip);
    public void PlayDeath() => PlaySfx(deathClip);

    private void PlaySfx(AudioClip clip)
    {
        if (!SfxOn)
            return;
        sfxSource.PlayOneShot(clip);
    }

    public void TriggerDistortion(float duration = 0.4f)
    {
        if (distortionRoutine != null)
            StopCoroutine(distortionRoutine);
        distortionRoutine = StartCoroutine(DistortionCoroutine(Mathf.Clamp(duration, 0.3f, 0.5f)));
    }

    private IEnumerator DistortionCoroutine(float duration)
    {
        isDistorted = true;
        musicDistortion.enabled = true;
        ApplyVolumes();
        yield return new WaitForSecondsRealtime(duration);
        isDistorted = false;
        musicDistortion.enabled = false;
        ApplyVolumes();
        distortionRoutine = null;
    }

    private void OnDisable()
    {
        if (distortionRoutine != null)
        {
            StopCoroutine(distortionRoutine);
            distortionRoutine = null;
        }
        isDistorted = false;
        musicDistortion.enabled = false;
        ApplyVolumes();
        PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
