using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveToGoal : MonoBehaviour
{

    public Transform[] allCheckpoint;
    public float speed;
    public float precision;
    public float rotationSpeed;

    private int currentGoalIndex = 0;
    Vector3 direction;
    private Transform goal;

    // Use this for initialization
    void Start()
    {
        goal = allCheckpoint[currentGoalIndex];
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //LookingTowardsTarget();

        TargetDirection();
        LookingTowardsTargetSmoothly();

        Debug.DrawRay(transform.position, direction);

        MoveTowardTarget();
    }

    void SetCurrentTarget()
    {
        currentGoalIndex++;
        if (currentGoalIndex == allCheckpoint.Length)
            currentGoalIndex = 0;

        goal = allCheckpoint[currentGoalIndex];
    }

    void MoveTowardTarget()
    {
        if (direction.magnitude > precision)
            transform.Translate(0, 0, Time.deltaTime * speed);
        else
          SetCurrentTarget();
    }

    void LookingTowardsTarget()
    {
        //looking towards target
        Vector3 lookAtGoal = new Vector3(goal.position.x, transform.position.y, goal.position.z);
        transform.LookAt(lookAtGoal);
    }

    void TargetDirection()
    {
        //direction towards target
        direction = goal.position - transform.position;
        direction.y = 0;

    }

    void LookingTowardsTargetSmoothly()
    {
        //looking toward target smoothly
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * rotationSpeed);

    }
}
