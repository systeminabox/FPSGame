
using UnityEngine;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider soundEffectsVolumeSlider;

    void Start()
    {
        masterVolumeSlider.value = AudioManager.Instance.GetVolume(AudioChannel.Master);
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        musicVolumeSlider.value = AudioManager.Instance.GetVolume(AudioChannel.Music);
        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        soundEffectsVolumeSlider.value = AudioManager.Instance.GetVolume(AudioChannel.SFX);
        soundEffectsVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    public void SetMasterVolume(float volume)
    {
        AudioManager.Instance.SetVolume(volume);
    }
    
    public void SetMusicVolume(float volume)
    {
        AudioManager.Instance.SetVolume(volume, AudioChannel.Music);
    }
    
    public void SetSFXVolume(float volume)
    {
        AudioManager.Instance.SetVolume(volume, AudioChannel.SFX);
    }
    
}
