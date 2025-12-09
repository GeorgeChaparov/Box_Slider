using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGameMenu : MonoBehaviour
{
    [SerializeField] private Animator Animator;

    [SerializeField] private GameObject ToggleDefaut;
    [SerializeField] private GameObject Toggle;
    [SerializeField] private GameObject Toggle2;
    [SerializeField] private Text HighScoreNumber;
    [SerializeField] private GameObject SetSpeedMod;
    private int HighScore;

    private void Start()
    {
        HighScore = int.Parse(HighScoreNumber.text);
        EnableToggles();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowSpeedModes()
    {
        if (Animator.GetBool("ShowSpeedModesPressed") == false)
        {
            Animator.SetBool("ShowSpeedModesPressed", true);
        }
        else
        {
            Animator.SetBool("ShowSpeedModesPressed", false);
        }
    }

    public void ShowHighScore()
    {
        if (Animator.GetBool("ShowHighScorePressed") == false)
        {
            Animator.SetBool("ShowHighScorePressed", true);
        }
        else
        {
            Animator.SetBool("ShowHighScorePressed", false);
        }
    }

    private void EnableToggles()
    {
        if (HighScore >= 2000 && HighScore < 4000)
        {
            SetSpeedMod.SetActive(true);
            ToggleDefaut.SetActive(true);
            Toggle.SetActive(true);
        }
        else if (HighScore >= 4000)
        {
            SetSpeedMod.SetActive(true);
            ToggleDefaut.SetActive(true);
            Toggle.SetActive(true);
            Toggle2.SetActive(true);
        }
    }
}