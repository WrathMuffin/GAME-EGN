using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static PlayerStateMachine;

public class FroggerController : MonoBehaviour
{
    [SerializeField] protected int leapDist = 4;
    [SerializeField] protected float leapSpeed = 10.0f;
    [SerializeField] protected float hp = 10f;

    [SerializeField] private LayerMask blockerLayer;

    //private Animator anime;
    protected bool isLeaping = false;

    private float currentHp;

    private float timer;


    private PlayerStateMachine stateMachine;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        //anime = GetComponent<Animator>();
        currentHp = hp;
        GameEvents.updateHP(currentHp);

        stateMachine = new PlayerStateMachine();
        stateMachine.ChangeState(new MovingState(HandleMove));
    }

    // Update is called once per frame
    protected virtual void Update()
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
        timer += Time.deltaTime;

        if (isLeaping)
        {
            return;
        }

        if (currentHp > 0.0f)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                TryLeap(Vector3.forward);
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                TryLeap(Vector3.left);
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                TryLeap(Vector3.back);
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                TryLeap(Vector3.right);
            }
        }
    }

    protected virtual void Rotation(Vector3 dir)
    {
        //  future lerp be here?
        transform.rotation = Quaternion.LookRotation(dir);
    }


    protected virtual bool TryLeap(Vector3 dir)
    {
        BoxCollider collider = GetComponent<BoxCollider>();

        Vector3 center = collider.bounds.center;
        Vector3 extents = collider.bounds.extents;

        if (Physics.BoxCast(center, extents, dir, out RaycastHit hit, transform.rotation, leapDist, blockerLayer))
        {
            // try leap is false because anything in the blocker layer is blocking the playeer
            return false;
        }

        Rotation(dir);
        StartCoroutine(Leap(dir));

        return true;
    }

    protected IEnumerator Leap(Vector3 dir)
    {
        isLeaping = true;

        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + dir * leapDist;

        float t = 0.0f;

        while (t < 1.0f)
        {
            t += Time.deltaTime * leapSpeed;

            transform.position = Vector3.Lerp(startPos, endPos, t);

            yield return null;
        }

        transform.position = endPos;

        isLeaping = false;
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
}
