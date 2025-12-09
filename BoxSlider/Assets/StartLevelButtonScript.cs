using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartLevelButtonScript : MonoBehaviour
{
    [SerializeField] private string name;
    [SerializeField] private int sceneIndex;
    void Start()
    {
        GetComponentInChildren<Text>().text = name;
    }

    public void StartScene()
    {
        SceneManager.LoadScene(sceneIndex, LoadSceneMode.Single);
    }
}
