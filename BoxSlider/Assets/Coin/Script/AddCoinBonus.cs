using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddCoinBonus : MonoBehaviour
{
    private Score CurrentScoreBonus;

    [SerializeField] private int bonusScore = 100;

    private void Start()
    {
        CurrentScoreBonus = FindObjectOfType<Score>();
    }

    private void OnTriggerEnter(Collider other)
    {    
        if (other.CompareTag("PlayerBody"))
        {
            CurrentScoreBonus.bonusFromCoin += bonusScore;
        }
    }
}
