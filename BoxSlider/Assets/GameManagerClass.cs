using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class GameManagerClass : MonoBehaviour
{
    [SerializeField] protected AudioClip deadSound;

    [SerializeField] protected CameraFollowPlayer StopFollow;
    [SerializeField] protected GameObject completeLevelUI;
    [SerializeField] protected Animator ScoreLevelUI;
    [SerializeField] protected GameObject InGameScore;
    [SerializeField] protected PauseMenu PauseMenu;

    [Header("SpawnDeadPlayer")]
    [SerializeField] protected GameObject player;
    [SerializeField] protected GameObject deadPlayer;

    [Header("SetHighScore")]
    [SerializeField] protected Score Score;
    [SerializeField] protected Text HighScore;
    [SerializeField] protected Text HighScoreTime;


    [SerializeField] protected PhysicMaterial groundPhyMat;

    protected virtual void Start()
    {
        if (PlayerPrefs.GetInt("ResetScore", 1) == 1)
        {
            PlayerPrefs.DeleteKey("HighScore");
            PlayerPrefs.SetInt("ResetScore", 0);
        }

        Application.targetFrameRate = 144;
        //Cursor.lockState = CursorLockMode.Locked;
        HighScore.text = PlayerPrefs.GetInt("HighScore", 0).ToString();
        HighScoreTime.text = PlayerPrefs.GetString("HighScoreTime", "00:00:000");
        StopFollow = GameObject.FindObjectOfType<CameraFollowPlayer>();
    }

    protected virtual void Update()
    {
        RestartLvlOnSpaceDownInMenu();
        EndGameOnFall();
    }

    protected void CompleteLevel()
    {
        completeLevelUI.SetActive(true);
        InGameScore.SetActive(false);
        ScoreLevelUI.enabled = true;
        SetHighScore();
        Cursor.lockState = CursorLockMode.None;
    }

    protected void SetHighScore()
    {
        if (Score.score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", Score.score);
            HighScore.text = Score.score.ToString();
            PlayerPrefs.SetString("HighScoreTime", Score.currentTimeText.text);
            HighScoreTime.text = Score.currentTimeText.text;
        }
    }

    public void EndGame(float timeToWaitBeforeSpawningDeadPlayer = 0.1f)
    {
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Rigidbody>().freezeRotation = false;
        player.GetComponent<Rigidbody>().AddForce(new Vector3(0, 0, 30f), ForceMode.Impulse);
        groundPhyMat.dynamicFriction = 0.75f;
        groundPhyMat.bounciness = 0.2f;

        AudioSource.PlayClipAtPoint(deadSound, player.transform.position);

        StartCoroutine(SpawnDeadPlayerAfterDead(timeToWaitBeforeSpawningDeadPlayer));
        StopFollow.gameOver = true;
        StopFollow.SetVelocityToPlayerVelocity();
        Score.enabled = false;
        Invoke("CompleteLevel", 2);
    }
    protected void RestartLvlOnSpaceDownInMenu()
    {
        if (completeLevelUI.activeInHierarchy == true && Input.GetKeyDown("space"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void EndGameOnFall()
    {
        try
        {
            if (player.transform.position.y < 0.95f && player.transform != null)
            {
                EndGame(0f);
            }
        }
        catch (Exception)
        {

            return;
        }
        
    }

    protected IEnumerator SpawnDeadPlayerAfterDead(float timeToWaitBeforeSpawningDeadPlayer = 0.1f)
    {
        yield return new WaitForSecondsRealtime(timeToWaitBeforeSpawningDeadPlayer);
        Instantiate(deadPlayer, player.transform.position, player.transform.rotation);
        Destroy(player);
    }

}
