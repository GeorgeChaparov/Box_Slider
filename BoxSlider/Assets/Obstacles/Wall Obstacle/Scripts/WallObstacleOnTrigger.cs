using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallObstacleOnTrigger : MonoBehaviour
{
    public Animator Wall;

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "PlayerBody")
        {
            Wall.SetBool("IsTriggered", true);
        }
    }
}
