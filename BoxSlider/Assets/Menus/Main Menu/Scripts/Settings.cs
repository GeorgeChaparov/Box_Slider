using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;

public class Settings : MonoBehaviour
{
    [SerializeField] private GameObject post_Prefab;
    private PostProcessVolume postProcessVolume;
    [SerializeField] private Toggle bloomToggle;
    private Bloom bloom;

    private void Start()
    {
        postProcessVolume = post_Prefab.GetComponent<PostProcessVolume>();
        postProcessVolume.profile.TryGetSettings(out bloom);
        
        if (PlayerPrefs.GetInt("Bloom", 1) == 1)
        {
            bloomToggle.isOn = true;
            bloom.active = true;
        }
        else if (PlayerPrefs.GetInt("Bloom") == 0)
        {
            bloomToggle.isOn = false;
            bloom.active = false;
        }
        
    }

    public void EnableDisableBloom()
    {
        if (bloomToggle.isOn)
        {
            bloom.active = true;
            PlayerPrefs.SetInt("Bloom", Convert.ToInt32(bloomToggle.isOn));
            PlayerPrefs.Save();
        }
        else if(!bloomToggle.isOn)
        {
            bloom.active = false;
            PlayerPrefs.SetInt("Bloom", Convert.ToInt32(bloomToggle.isOn));
            PlayerPrefs.Save();
        }
        
    }
}
