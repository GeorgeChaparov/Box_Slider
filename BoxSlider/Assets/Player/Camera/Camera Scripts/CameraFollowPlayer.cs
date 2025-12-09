using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public Transform playerTransform;
    public Rigidbody PlayerRb;
    public Vector3 offset;
    private Rigidbody CameraRb;


    public bool gameOver = false;
    public int s = 0;

    private void Start()
    {
        CameraRb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!gameOver)
        {
            transform.position = playerTransform.position + offset;
        }
    }

    public void SetVelocityToPlayerVelocity()
    {
        CameraRb.velocity = new Vector3( PlayerRb.velocity.x, 6, PlayerRb.velocity.z);
    }
}