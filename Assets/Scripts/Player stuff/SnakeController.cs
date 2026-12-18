using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UIElements;
using static PlayerStateMachine;

public class SnakeController : MonoBehaviour
{
    [SerializeField] protected int leapDist = 4;
    [SerializeField] protected float leapSpeed = 10.0f;
    [SerializeField] private float duration = 0.0f;
    [SerializeField] protected float hp = 10f;

    [SerializeField] protected GameObject bodyPrefab;

    [SerializeField] private LayerMask blockerLayer;

    private PlayerStateMachine stateMachine;


    //private Animator anime;
    protected bool isLeaping = false, isLeft = false, isRight = false;
    private float rotAngle, timer, currentHp;
    private int waitGrow = 0;

    private GameObject newBody;

    private List<Transform> bodySegments = new List<Transform>();

    private Vector3 prevPos;

    private Quaternion prevRot;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        //anime = GetComponent<Animator>();
        currentHp = hp;
        GameEvents.updateHP(currentHp);

        rotAngle = transform.eulerAngles.y;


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

        if (other.CompareTag("Food"))
        {
            GrowBody();
        }
    }



    private void HandleMove()
    {
        timer += Time.deltaTime;

        if (/*isLeaping || */currentHp <= 0.0f)
        {
            return;
        }

        if (currentHp > 0)
        {

            if (Input.GetKeyDown(KeyCode.A))
            {
                rotAngle += -90.0f;
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                rotAngle += 90.0f;
            }
        }

        transform.rotation = Quaternion.Euler(0.0f, rotAngle, 0.0f);

        if (timer >= duration)
        {
            TryLeap(transform.forward);

            timer = 0.0f;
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


        List<Vector3> startPos = new List<Vector3>();
        List<Quaternion> startRot = new List<Quaternion>();

        //Vector3 startPos = transform.position;
        //Vector3 endPos = startPos + dir * leapDist;

        startPos.Add(transform.position);
        startRot.Add(transform.rotation);

        foreach (Transform segment in bodySegments)
        {
            startPos.Add(segment.position);
            startRot.Add(segment.rotation);
        }




        List<Vector3> endPos = new List<Vector3>();
        List<Quaternion> endRot = new List<Quaternion>();

        //Vector3 startPos = transform.position;
        //Vector3 endPos = startPos + dir * leapDist;

        endPos.Add(transform.position + dir * leapDist);
        endRot.Add(Quaternion.LookRotation(dir));

        for (int i = 0; i < bodySegments.Count; i++)
        {
            endPos.Add(startPos[i]);
            endRot.Add(startRot[i]);
        }



        float t = 0.0f;

        while (t < 1.0f)
        {
            t += Time.deltaTime * leapSpeed;

            transform.position = Vector3.Lerp(startPos[0], endPos[0], t);
            transform.rotation = Quaternion.Slerp(startRot[0], endRot[0], t);


            for (int i = 0; i < bodySegments.Count; i++)
            {
                Transform segment = bodySegments[i];

                segment.position = Vector3.Lerp(startPos[i + 1], endPos[i + 1], t);
                segment.rotation = Quaternion.Slerp(startRot[i + 1], endRot[i + 1], t);
            }

            yield return null;
        }

        transform.position = endPos[0];
        transform.rotation = endRot[0];

        for (int i = 0; i < bodySegments.Count; i++)
        {
            bodySegments[i].position = endPos[i + 1];
            bodySegments[i].rotation = endRot[i + 1];
        }


        isLeaping = false;

        while (waitGrow > 0)
        {
            waitGrow--;
            GrowBody();
        }
    }

    public void GrowBody()
    {
        //newBody = Instantiate(bodyPrefab, currPos, currPos);

        if (isLeaping)
        {
            waitGrow++;
            return;
        }

        Vector3 spawnPos;
        Quaternion spawnRot;

        if (bodySegments.Count > 0)
        {
            spawnPos = bodySegments[bodySegments.Count - 1].position;// - bodySegments[bodySegments.Count - 1].forward * leapDist;
            spawnRot = bodySegments[bodySegments.Count - 1].rotation;
        }

        else
        {
            spawnPos = transform.position;//// - transform.forward * leapDist;
            spawnRot = transform.rotation;
        }

        GameObject newBody = Instantiate(bodyPrefab, spawnPos, spawnRot);

        bodySegments.Add(newBody.transform);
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