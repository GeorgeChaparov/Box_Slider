using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject TouchControlsUI;
    [SerializeField] private GameObject PauseMenuUI;
    [SerializeField] private GameObject Score;

    private bool isUsingTouchControls = false;

    public void PauseResume()
    {
        PauseResume(default);
    }
    public void PauseResume(InputAction.CallbackContext context)
    {
        PauseMenuUI.SetActive(!PauseMenuUI.activeSelf);

        if (PauseMenuUI.activeSelf)
        {
            if (TouchControlsUI.activeSelf)
            {
                isUsingTouchControls = true;
                TouchControlsUI.SetActive(!TouchControlsUI.activeSelf);
            }
            Score.SetActive(false);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            if (isUsingTouchControls)
            {
                TouchControlsUI.SetActive(!TouchControlsUI.activeSelf);
            }
            Score.SetActive(true);
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }

    public void Quit()
    {
        Application.Quit();
    }
}
