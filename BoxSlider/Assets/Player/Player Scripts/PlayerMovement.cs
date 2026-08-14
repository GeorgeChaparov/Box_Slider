using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Animator playerAnimator;
    public Rigidbody rb;
    public Transform playerTransform;

    [SerializeField] private AudioClip jumpSound;

    [SerializeField] private float forwardForce = 4000f;
    [SerializeField] private float sidwaysForce = 30f;

    private float slowOnMoveingSideways = 30f;

    [SerializeField] private float jumpForce = 80f;

    [SerializeField] private float speedPadForce = 10000f;
    [SerializeField] private float slowPadForce = 2000f;
    private bool onEar = false;

    private bool speed10002000 = false;
    private bool speed20003000 = false;
    private bool speed30004000 = false;
    private bool speed40005000 = false;
    private bool speed50006000 = false;
    private bool speed60007000 = false;

    private bool isMoveingSideways = false;

    public bool speedTwoActive = false;
    public bool speedFourActive = false;
    public bool setSpeedActive = false;

    private bool isInSlowPad = false;

    private PlayerInputActions playerInputActions;
    private float leftRightInput;

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();
    }


    private void Update()
    {
        #region Set Speed
        if (playerTransform.position.z >= 1000 && playerTransform.position.z < 2000 && speed10002000 == false)
        {
            forwardForce = 5000;
            sidwaysForce = 40;      

            speed10002000 = true;
        }

        if (speedTwoActive == true)
        {
            speed10002000 = true;

            if (setSpeedActive == false)
            {
                speed10002000 = true;
                forwardForce = 6000;
                sidwaysForce = 50;
                jumpForce = 3;

                setSpeedActive = true;
            }         
        }
        else if (playerTransform.position.z >= 2000 && playerTransform.position.z < 3000 && speed20003000 == false)
        {
            forwardForce = 6000;
            sidwaysForce = 50;
            jumpForce = 3;

            speed20003000 = true;
        }

        if (playerTransform.position.z >= 3000 && playerTransform.position.z < 4000 && speed30004000 == false)
        {
            forwardForce = 7000;
            sidwaysForce = 60;
            slowOnMoveingSideways = 100;

            speed30004000 = true;
        }       

        if (speedFourActive == true)
        {
            speed10002000 = true;
            speed20003000 = true;
            speed30004000 = true;

            if (setSpeedActive == false)
            {
                forwardForce = 8000;
                sidwaysForce = 70;             
                slowOnMoveingSideways = 100;
                jumpForce = 2.5f;

                setSpeedActive = true;
            }         
        }
        else if (playerTransform.position.z >= 4000 && playerTransform.position.z < 5000 && speed40005000 == false)
        {
            forwardForce = 8000;
            sidwaysForce = 70;
            jumpForce = 2.5f;

            speed40005000 = true;
        }
        
        if (playerTransform.position.z >= 5000 && playerTransform.position.z < 6000 && speed50006000 == false)
        {
            forwardForce = 9000;
            sidwaysForce = 80;
            jumpForce = 60;

            speed50006000 = true;
        }

        if (playerTransform.position.z >= 6000 && speed60007000 == false)
        {
            forwardForce = 10000;
            sidwaysForce = 90;
            slowOnMoveingSideways = 1500;

            speed60007000 = true;
        }
        #endregion

        leftRightInput = playerInputActions.Player.MoveSideways.ReadValue<float>();
    }

    void FixedUpdate()
    {
        MoveSideways();
        MoveForward();
    }

    private void OnTriggerEnter(Collider other)
    {
        DieOnTrigger(other);

        #region Enter Speed Pad
        if (other.tag == "SpeedPad")
        {
            sidwaysForce += 30f;
            forwardForce += speedPadForce;
        }
        #endregion

        #region Enter Slow Pad
        if (other.tag == "SlowPad" && forwardForce >= 4000)
        {
            sidwaysForce -= 10f;
            forwardForce -= slowPadForce;
            isInSlowPad = true;
        }
        #endregion
    }
    private void OnTriggerExit(Collider other)
    {
        #region Exit Speed Pad
        if (other.tag == "SpeedPad")
        {
            forwardForce -= speedPadForce;
            sidwaysForce -= 30f;
            
        }
        #endregion

        #region Exit Slow Pad
        if (other.tag == "SlowPad" && isInSlowPad == true)
        {
            sidwaysForce += 10f;
            forwardForce += slowPadForce;
            isInSlowPad = false;
        }
        #endregion
    }
    private void OnCollisionEnter(Collision collision)
    {
        DieOnCollision(collision);

        if (collision.collider.tag == "Ground")
        {
            onEar = false;
        }    
    }


    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && onEar == false)
        {
            StartCoroutine(JumpAction(context));
        }
    }
    IEnumerator JumpAction(InputAction.CallbackContext context)
    {
        playerAnimator.SetBool("Jump", true);
        AudioSource.PlayClipAtPoint(jumpSound, playerAnimator.transform.position);

        yield return new WaitForSeconds(0.04f);

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        playerAnimator.SetBool("Jump", false);

        onEar = true;
    }


    private void MoveSideways()
    {
        playerAnimator.SetBool("MovingRight", false);
        playerAnimator.SetBool("MovingLeft", false);

        if (leftRightInput == 0)
        {
            if (isMoveingSideways)
            {
                forwardForce += slowOnMoveingSideways;
                isMoveingSideways = false;
            }
            return;
        }

        if (leftRightInput > 0) //If pressing D
        {
            playerAnimator.SetBool("MovingRight", true);
            rb.AddForce(sidwaysForce * Time.fixedDeltaTime * leftRightInput, 0, 0, ForceMode.VelocityChange);
            if (isMoveingSideways == false)
            {
                forwardForce -= slowOnMoveingSideways;
            }
            isMoveingSideways = true;
        }

        if (leftRightInput < 0) //If pressing A
        {
            playerAnimator.SetBool("MovingLeft", true);
            rb.AddForce(-sidwaysForce * Time.fixedDeltaTime * -leftRightInput, 0, 0, ForceMode.VelocityChange);
            if (isMoveingSideways == false)
            {
                forwardForce -= slowOnMoveingSideways;
            }
            isMoveingSideways = true;
        }
    }
    private void MoveForward()
    {
        rb.AddForce(0, 0, forwardForce * Time.fixedDeltaTime);
    }
    public void Crouch(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            playerAnimator.SetBool("ControllPressed", true);
            playerAnimator.enabled = true;
        }

        if (context.canceled)
        {
            playerAnimator.SetBool("ControllPressed", false);
            playerAnimator.SetBool("isCrouching", false);
        }
    }

    private void DieOnTrigger(Collider other)
    {
        if (other.tag == "Obstacle")
        {
            FindObjectOfType<GameManagerClass>().EndGame();
        }

        if (other.tag == "Border")
        {
            FindObjectOfType<GameManagerClass>().EndGame();
        }
    }
    private void DieOnCollision(Collision collision)
    {
        if (collision.collider.tag == "Obstacle")
        {
            FindObjectOfType<GameManagerClass>().EndGame();
        }

        if (collision.collider.tag == "SwingBallObstacle")
        {
            FindObjectOfType<GameManagerClass>().EndGame();
        }
    }

    public void OnSwipe(InputAction.CallbackContext context)
    {
        
        if (context.started)
        {
            
        }
    }
}