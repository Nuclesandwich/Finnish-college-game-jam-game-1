using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Audio : MonoBehaviour
{
    [SerializeField] Slider volumeSlider;

    public TextMeshProUGUI numberText;

    private void Start()
    {
        if(!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 100);
            Load();
        }

        else
        {
            Load();
        }
    }
    public void SetNumberText(float value)
    {
        numberText.text = value.ToString();
    }

    public void ChangeVolumeSlider()
    {
        AudioListener.volume = volumeSlider.value;
        Save();
    }

    private void Load()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("musicVolume");
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("musicVolume", volumeSlider.value);
    }
}
