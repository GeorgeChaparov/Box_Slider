using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject Controls;
    [SerializeField] private GameObject PlayMenu;
    [SerializeField] private GameObject Settings;
    [SerializeField] private GameObject Levels;

    private void Start()
    {
        Application.targetFrameRate = 144;
    }
    public void GetToLevels()
    {
        Levels.SetActive(true);
        PlayMenu.SetActive(false);
    }

    public void GetToControls()
    {
        Controls.SetActive(true);
        PlayMenu.SetActive(false);
    }

    public void BackToMenu()
    {
        Controls.SetActive(false);
        PlayMenu.SetActive(true);
        Settings.SetActive(false);
        Levels.SetActive(false);
    }

    public void GetToSettings()
    {
        Settings.SetActive(true);
        PlayMenu.SetActive(false);
    }
}
