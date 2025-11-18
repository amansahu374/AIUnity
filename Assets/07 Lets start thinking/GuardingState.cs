using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardingState : StateMachineBehaviour
{
    public float speed = 2f;
    public float rotSpeed = 2f;

    private GameObject[] allwayPoints;
    private Transform currentSpot;
    private Transform npc;

    //OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        allwayPoints = GameObject.FindGameObjectsWithTag("wp");
        currentSpot = allwayPoints[0].transform;
        npc = animator.transform;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Vector3 dist = currentSpot.position - npc.transform.position;

        if (dist.magnitude > 1)
        {
            npc.transform.rotation = Quaternion.Slerp(npc.transform.rotation, Quaternion.LookRotation(dist), Time.deltaTime * rotSpeed);
            npc.transform.Translate(0, 0, Time.deltaTime * speed);
        }
        else
        {
            currentSpot = allwayPoints[Random.Range(0, allwayPoints.Length)].transform;
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
