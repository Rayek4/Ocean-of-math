using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SaveSettings : MonoBehaviour
{
    private AudioSource audioSource;

    public Slider vloumeSlider;

    private float MusicVolume = 0.3f;

    void Start()
    {
        audioSource= GameObject.FindObjectOfType<AudioSource>();
        
        MusicVolume = PlayerPrefs.GetFloat("volume");
        audioSource.volume = MusicVolume;
        vloumeSlider.value= MusicVolume;
        MusicVolume = 0.5f;

    }

    // Update is called once per frame
    void Update()
    {
        audioSource.volume = MusicVolume;
        PlayerPrefs.SetFloat("volume", MusicVolume);
    }

    public void VolumeUpdater(float volume)
    {
        MusicVolume= volume;    
    }
}
