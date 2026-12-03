using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Mixer : MonoBehaviour
{
    public AudioMixer MixerMusic;
    public AudioMixer MixerSound;

    [Header("Music Mute Button")]
    public Button musicButton;
    public Image musicButtonImage;
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;

    [Header("Sound Mute Button")]
    public Button soundButton;
    public Image soundButtonImage;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;


    [Header("Vibration Button")]
    public Button vibrationButton;
    public Image vibrationButtonImage;
    public Sprite vibrationOnSprite;
    public Sprite vibrationOffSprite;

    private bool isVibrationOn;


    public bool isMusicMuted;
    public bool isSoundMuted;



    void Start()
    {
        // Default ON if not set
        if (!PlayerPrefs.HasKey("vibrate"))
            PlayerPrefs.SetInt("vibrate", 1);

        isVibrationOn = PlayerPrefs.GetInt("vibrate", 1) == 1;

        // Load mute states
        if (!PlayerPrefs.HasKey("MusicMute")) PlayerPrefs.SetInt("MusicMute", 0);
        if (!PlayerPrefs.HasKey("SoundMute")) PlayerPrefs.SetInt("SoundMute", 0);

        isMusicMuted = PlayerPrefs.GetInt("MusicMute") == 1;
        isSoundMuted = PlayerPrefs.GetInt("SoundMute") == 1;

        // Apply states
        ApplyMuteState();
        UpdateButtonSprite(vibrationButtonImage, !isVibrationOn, vibrationOnSprite, vibrationOffSprite);

        if(musicButton!=null)
            musicButton.onClick.AddListener(ToggleMusicMute);
        if(soundButton!=null)
            soundButton.onClick.AddListener(ToggleSoundMute);
        if(vibrationButton!=null)
            vibrationButton.onClick.AddListener(ToggleVibration);
        PlayerPrefs.Save();
    }


    public void ToggleMusicMute()
    {
        isMusicMuted = !isMusicMuted;

        if (isMusicMuted)
        {
            MixerMusic.SetFloat("Music", -80f);
            PlayerPrefs.SetInt("MusicMute", 1);
        }
        else
        {
            MixerMusic.SetFloat("Music", 0f); // Restore to full volume or your preferred default
            PlayerPrefs.SetInt("MusicMute", 0);
        }
        PlayerPrefs.Save();


        UpdateButtonSprite(musicButtonImage, isMusicMuted, musicOnSprite, musicOffSprite);
        HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Medium);
    }

    public void ToggleSoundMute()
    {
        isSoundMuted = !isSoundMuted;

        if (isSoundMuted)
        {
            MixerSound.SetFloat("SFX", -80f);
            PlayerPrefs.SetInt("SoundMute", 1);
        }
        else
        {
            MixerSound.SetFloat("SFX", 0f); // Restore to full volume or your preferred default
            PlayerPrefs.SetInt("SoundMute", 0);
        }
        PlayerPrefs.Save();

        UpdateButtonSprite(soundButtonImage, isSoundMuted, soundOnSprite, soundOffSprite);
        HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Medium);

    }

    private void ApplyMuteState()
    {
        // Music
        if (isMusicMuted)
        {
            MixerMusic.SetFloat("Music", -80f);
        }
        else
        {
            MixerMusic.SetFloat("Music", 0f);
        }
        PlayerPrefs.Save();

        UpdateButtonSprite(musicButtonImage, isMusicMuted, musicOnSprite, musicOffSprite);

        // Sound
        if (isSoundMuted)
        {
            MixerSound.SetFloat("SFX", -80f);
        }
        else
        {
            MixerSound.SetFloat("SFX", 0f);
        }
        PlayerPrefs.Save();

        UpdateButtonSprite(soundButtonImage, isSoundMuted, soundOnSprite, soundOffSprite);
    }

    private void UpdateButtonSprite(Image image, bool isMuted, Sprite onSprite, Sprite offSprite)
    {
        if (image != null)
        {
            image.sprite = isMuted ? offSprite : onSprite;
        }
    }

    public void ToggleVibration()
    {
        isVibrationOn = !isVibrationOn;
        if (isVibrationOn)
        {
            vibrate(HapticManager.HapticType.Success);
        }
        else
        {
            vibrate(HapticManager.HapticType.Failure);
        }
        PlayerPrefs.SetInt("vibrate", isVibrationOn ? 1 : 0);

        UpdateButtonSprite(vibrationButtonImage, !isVibrationOn, vibrationOnSprite, vibrationOffSprite);

    }

   

    public void vibrate(HapticManager.HapticType hapticType)
    {
        if (isVibrationOn && HapticManager.Instance != null)
        {
            HapticManager.Instance.PlayHaptic(hapticType);
            Debug.LogError("Is Vibrating");
        }
    }

   
}
