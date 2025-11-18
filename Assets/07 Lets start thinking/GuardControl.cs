using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardControl : MonoBehaviour
{
    //public enum State { Guarding, Chasing, Shooting}

    public Transform player;
    //public State guardState = State.Guarding;
    //public float speed = 2f;
    //public float rotSpeed = 2f;
    public float visDist = 20f;
    public float visAngle = 30f;
    //public float shootDist = 5f;

    //private GameObject[] allwayPoints;
    //private Transform currentSpot;

    //private void Start()
    //{
    //    allwayPoints = GameObject.FindGameObjectsWithTag("wp");
    //    currentSpot = allwayPoints[0].transform;
    //}
    
    void Update()
    {
        Vector3 direction = player.position - transform.position;
        float angle = Vector3.Angle(direction, transform.forward);

        if (direction.magnitude < visDist && angle < visAngle)
            GetComponent<Animator>().SetFloat("distance",(player.position - transform.position).magnitude);
        else
            GetComponent<Animator>().SetFloat("distance",50);

        //if (direction.magnitude < visDist && angle < visAngle)
        //{
        //    //look at player
        //    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * rotSpeed);

        //    if (direction.magnitude < shootDist)
        //    {
        //        guardState = State.Shooting;
        //    }
        //    else
        //    {
        //        guardState = State.Chasing;
        //    }
        //}
        //else
        //    guardState = State.Guarding;

        //switch (guardState)
        //{
        //    case State.Guarding:
        //        Guard();
        //        break;
        //    case State.Chasing:
        //        Chasing();
        //        break;
        //    case State.Shooting:
        //        Shooting();
        //        break;
        //}
    }

    //void Guard()
    //{
    //    Vector3 dist = currentSpot.position - transform.position;

    //    if(dist.magnitude > 1)
    //    {
    //        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dist), Time.deltaTime * rotSpeed);
    //        transform.Translate(0, 0, Time.deltaTime * speed);
    //    }
    //    else
    //    {
    //        currentSpot = allwayPoints[Random.Range(0, allwayPoints.Length)].transform;
    //    }
    //}

    //void Chasing()
    //{
    //    transform.Translate(0,0,Time.deltaTime * speed);
    //}

    //void Shooting()
    //{

    //}

    void OnDrawGizmos()
    {
        //Gizmos.color = Color.red;
        //Gizmos.DrawLine(transform.position, transform.forward * visDist);
        //if (!mat)
        //{
        //    Debug.LogError("Please Assign a material on the inspector");
        //    return;
        //}
        ////GL.PushMatrix();
        ////GL.LoadOrtho();
        //GL.Begin(GL.LINES);
        //mat.SetPass(0);
        //GL.Color(Color.red);

        //float triangleBase = Mathf.Tan((visAngle/2)* Mathf.Deg2Rad) * visDist;
        //Vector3 forward = transform.forward * visDist;
        //float currentAngle = transform.rotation.eulerAngles.y;
        //Debug.Log(currentAngle);

        //float hypotnese = visDist / Mathf.Cos(visAngle * Mathf.Deg2Rad);
        
        //float rightX = Mathf.Cos((90 - currentAngle - (visAngle/2)) * Mathf.Deg2Rad) * hypotnese;
        //float rightZ = Mathf.Cos((currentAngle) * Mathf.Deg2Rad) * hypotnese;

        //float leftX = Mathf.Cos((currentAngle + (visAngle / 2)) * Mathf.Deg2Rad) * hypotnese;
        //float leftZ = Mathf.Cos((currentAngle - (visAngle / 2)) * Mathf.Deg2Rad) * hypotnese;

        //GL.Vertex3(transform.position.x, transform.position.y, transform.position.z);
        //GL.Vertex3(rightX, 0, rightZ);
        ////GL.Vertex3(leftX, 0, leftZ);
        //GL.End();
        //GL.PopMatrix();
    }
}
