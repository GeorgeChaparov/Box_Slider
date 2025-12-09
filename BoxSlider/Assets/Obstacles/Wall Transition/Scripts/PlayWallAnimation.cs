using UnityEngine;

public class PlayWallAnimation : MonoBehaviour
{

    [SerializeField] private Animator MyAnimation;
    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerBody"))
        {
            this.MyAnimation.SetBool("Play wall up", true);
        }
        
    }
}

