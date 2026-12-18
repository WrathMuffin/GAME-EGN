using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerState : MonoBehaviour
{
    public virtual void EnterState()
    {

    }

    public virtual void UpdateState()
    {

    }

    public virtual void ExitState()
    {

    }
}

public class PlayerStateMachine
{
    private PlayerState currentState;


    public void ChangeState(PlayerState newState)
    {
        currentState?.ExitState(); // ? is same as if null then dont doanythign, if not null then doit

        currentState = newState;

        currentState?.EnterState();
    }


    // Update is called once per frame
    public void UpdateState()
    {
        //if (currentState != null)
        //{
        currentState?.UpdateState();
        //}
    }

    public class MovingState : PlayerState
    {
        private Action move;

        public MovingState(Action _move)
        {
            this.move = _move;
        }

        public override void UpdateState()
        {
            move?.Invoke();
        }
    }

    public class DeadState : PlayerState
    {
        private GameObject player;

        public DeadState(GameObject _player)
        {
            this.player = _player;
        }

        public override void EnterState()
        {
            Vector3 scale = player.transform.localScale;

            player.transform.localScale = new Vector3(scale.x, scale.y * 0.1f, scale.z);

            // be red for all materrials

            Renderer[] renderers = player.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer renderer in renderers)
            {
                foreach (Material material in renderer.materials)
                {
                    //material.SetColor("_Color", Color.red);
                    material.SetColor("_BaseColor", Color.red);
                }
            }
        }
    }
}
