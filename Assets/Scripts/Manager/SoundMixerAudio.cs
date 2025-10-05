using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    public void SetMainVolume(float volume)
    {
        audioMixer.SetFloat("Main", volume);
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("Music", volume);
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFX", volume);
    }
}
