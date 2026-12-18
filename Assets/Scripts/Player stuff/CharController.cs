using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlayerStateMachine;

public class CharController : MonoBehaviour
{
    //[SerializeField] private Transform respawnPoint;

    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float jumpPow = 10.0f;
    [SerializeField] private float gravity = -50.0f;
    [SerializeField] protected float hp = 10f;
    [SerializeField] protected float rotateSpeed = 67.0f;

    private float currentHp;
    private CharacterController charCon;
    private Vector3 playerVel;
    private bool isGrounded;
    //private Rigidbody rb;

    private PlayerStateMachine stateMachine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHp = hp;
        GameEvents.updateHP(currentHp);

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


    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Animals"))
        {
            Hit();
        }
    }

    private void HandleMove()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        //float rotate = x * rotateSpeed * Time.deltaTime; // tank controol with a aadn d to look left n right


        if (currentHp > 0.0f)
        {
            isGrounded = charCon.isGrounded;

            if (isGrounded && playerVel.y < 0.0f)
            {
                playerVel.y = 0.0f;
            }

            if (Input.GetAxis("Jump") == 1.0f && isGrounded)
            {
                playerVel.y += Mathf.Sqrt(jumpPow * -3.0f * gravity);
            }

            playerVel.y += gravity * Time.deltaTime;

            Vector3 move = new Vector3(x, 0, y);
            //Vector3 move = transform.right * x + transform.forward * y; // tank controll TOO?
            //Vector3 move = transform.forward * y; /// also tnak control

            if (move.magnitude >= .1f) // basicaly checsk if is moving or not (if move totals over 0.1f)
            {
                Quaternion rotFinal = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, rotFinal, rotateSpeed * Time.deltaTime);
            }

            //gameObject.transform.Rotate(0.0f, rotate, 0.0f); // tank controol


            charCon.Move(move * speed * Time.deltaTime);
            charCon.Move(playerVel * Time.deltaTime);
        }
    }

    public void Hit()
    {
        currentHp -= 1.0f;
        GameEvents.updateHP(currentHp);
        Debug.Log("Ouch! HP is now " + currentHp);

        if (currentHp <= 0.0f)
        {
            currentHp = 0.0f;
            GameEvents.updateHP(currentHp);
            Debug.Log("You dead");

            Dead();
        }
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
