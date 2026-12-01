using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{

    [SerializeField] AudioMixer mixer;


    /// <summary>
    /// Sets volume based on slider.
    /// Assumes slider value is normalized
    /// </summary>
    /// <param name="value"></param>
    /// <param name="slider"></param>
    /// <param name="volumeParamName"></param>
    public void SetVolume(float value, string volumeParamName)
    {
        float decibels = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
        mixer.SetFloat(volumeParamName, decibels);
    }

    public void SetMasterVolume(float value)
    {
        SetVolume(value, VolumeParamNames.Master);
    }

    public void SetMusicVolume(float value)
    {
        SetVolume(value, VolumeParamNames.Music);
    }

    public void SetSFXVolume(float value)
    {
        SetVolume(value, VolumeParamNames.SFX);
    }
}

public static class VolumeParamNames
{
    public static string Music = "VolumeMusic";
    public static string Master = "VolumeMaster";
    public static string SFX = "VolumeSFX";
}
