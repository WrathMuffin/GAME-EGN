using UnityEngine;
using static PlayerStateMachine;

public class CharController : MonoBehaviour
{
    public float speed = 5f, jumpPow = 10f, gravity = -10f;
    //[SerializeField] private Transform respawnPoint;


    private CharacterController charCon;
    private Vector3 playerVel;
    private bool isGrounded;
    //private Rigidbody rb;

    private PlayerStateMachine stateMachine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        charCon = GetComponent<CharacterController>();
        //rb = GetComponent<Rigidbody>();

        stateMachine = new PlayerStateMachine();
        stateMachine.ChangeState(new MovingState(HandleMove));
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine.UpdateState();

        if (Input.GetKeyDown(KeyCode.R))
        {
            ScenesManager.Instance.RestartGame();
        }

        if (Input.GetKey(KeyCode.E))
        {
            ScenesManager.Instance.ShowTimeElapsed();
        }
    }


    private void HandleMove()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        isGrounded = charCon.isGrounded;

        if (isGrounded && playerVel.y < 0)
        {
            playerVel.y = 0f;
        }

        if (Input.GetAxis("Jump") == 1 && isGrounded)
        {
            playerVel.y += Mathf.Sqrt(jumpPow * -3.0f * gravity);
        }

        playerVel.y += gravity * Time.deltaTime;
        Vector3 move = transform.right * x + transform.forward * y;

        charCon.Move(move * speed * Time.deltaTime);
        charCon.Move(playerVel * Time.deltaTime);
    }


    public void Dead()
    {
        stateMachine.ChangeState(new DeadState(gameObject));
    }

    //public void Respawn()
    //{
    //transform.position = respawnPoint.position;
    //transform.rotation = respawnPoint.rotation;
    //}
}
