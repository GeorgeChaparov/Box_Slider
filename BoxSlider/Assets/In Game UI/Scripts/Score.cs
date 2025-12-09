using System;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    float currentTime;
    public Text currentTimeText;
    public int score;
    public Text scoreTime;
    public Transform PlayerPosition;
    public Text ScoreLvlRestart;
    public Text TextLvlRestart;
    public TimeSpan time;
    public int bonusFromCoin = 0;
    void Start()
    {
        PlayerPosition = GameObject.FindGameObjectWithTag("Player").transform;
        currentTime = 0;
    }


    protected virtual void Update()
    {
        currentTime = Time.timeSinceLevelLoad;
        score = Mathf.RoundToInt(PlayerPosition.position.z - currentTime + bonusFromCoin);
        scoreTime.text = score.ToString();
        time = TimeSpan.FromSeconds(currentTime);
        currentTimeText.text = time.ToString(@"mm\:ss\:fff");
        ScoreLvlRestart.text = score.ToString();
        TextLvlRestart.text = time.ToString(@"mm\:ss\:fff");
    }
}
