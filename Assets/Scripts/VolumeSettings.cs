using System;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
   [SerializeField] private Slider _masterVolumeSlider;
   [SerializeField] private Slider _musicVolumeSlider;
   [SerializeField] private Slider _sfxVolumeSlider;
   [SerializeField] private Slider _dialogueVolumeSlider;
   
   [SerializeField] private TextMeshProUGUI _masterVolumeValue;
   [SerializeField] private TextMeshProUGUI _musicVolumeValue;
   [SerializeField] private TextMeshProUGUI _sfxVolumeValue;
   [SerializeField] private TextMeshProUGUI _dialogueVolumeValue;

   public void UpdateAllSliders()
   {
      UpdateMasterVolume();
      UpdateMusicVolume();
      UpdateSFXVolume();
      UpdateDialogueVolume();
   }

   private void UpdateMasterVolume()
   {
      float volume = AudioManager.Instance.GetVolume(AudioChannel.Master);
      _masterVolumeSlider.value = volume;
      _masterVolumeValue.text = $"{GetFriendlyValue(volume)}%";
   }

   private void UpdateMusicVolume()
   {
      float volume = AudioManager.Instance.GetVolume(AudioChannel.Music);
      _musicVolumeSlider.value = volume;
      _musicVolumeValue.text = $"{GetFriendlyValue(volume)}%";
   }
   private void UpdateSFXVolume()
   {
      float volume = AudioManager.Instance.GetVolume(AudioChannel.SFX);
      _sfxVolumeSlider.value = volume;
      _sfxVolumeValue.text = $"{GetFriendlyValue(volume)}%";
   }
   private void UpdateDialogueVolume()
   {
      float volume = AudioManager.Instance.GetVolume(AudioChannel.Dialogue);
      _dialogueVolumeSlider.value = volume;
   }
   
   public void SetMusicVolume()
   {
      float volume = _musicVolumeSlider.value;
      AudioManager.Instance.SetVolume(volume, AudioChannel.Music);
      _musicVolumeValue.text = $"{GetFriendlyValue(volume)}%";
   }
   public void SetSFXVolume()
   {
      float volume = _sfxVolumeSlider.value;
      AudioManager.Instance.SetVolume(volume, AudioChannel.SFX);
      _sfxVolumeValue.text = $"{GetFriendlyValue(volume)}%";
   }
   public void SetDialogueVolume()
   {
      float volume = _dialogueVolumeSlider.value;
      AudioManager.Instance.SetVolume(volume, AudioChannel.Dialogue);
      _dialogueVolumeValue.text = $"{GetFriendlyValue(volume)}%";
   }
   public void SetMasterVolume()
   {
      float volume = _masterVolumeSlider.value;
      AudioManager.Instance.SetVolume(volume, AudioChannel.Master);
      _masterVolumeValue.text = $"{GetFriendlyValue(volume)}%";
   }

   public int GetFriendlyValue(float volume)
   {
      return (int) (volume * 100);
   }
}
