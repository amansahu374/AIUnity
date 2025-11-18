
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Flee : MonoBehaviour
{
    public GameObject[] allPlayers;
    public GameObject[] allGoals;

    public float detectionRadius = 5f;
    public float FleeRadius = 5f;

    public void BombDropped(Vector3 position)
    {
        foreach (var item in allPlayers)
        {
            if (Vector3.Distance(item.transform.position, position) < detectionRadius)
            {
                Vector3 fleeDir = (item.transform.position - position).normalized;
                Vector3 newPos = item.transform.position + fleeDir * FleeRadius;
                newPos.y = 0;
                NavMeshPath nm = new NavMeshPath();
                item.GetComponent<NavMeshAgent>().CalculatePath(newPos, nm);
                if(nm.status != NavMeshPathStatus.PathInvalid)
               // try
                {
                    item.GetComponent<NavMeshAgent>().SetDestination(nm.corners[nm.corners.Length-1]);
                    item.GetComponent<NavMeshAgent>().speed = 10f;
                }
            }

        }
    }

    // Start is called before the first frame update
    void Start()
    {
        allPlayers = GameObject.FindGameObjectsWithTag("Player");
        allGoals = GameObject.FindGameObjectsWithTag("Goal");

        foreach (var item in allPlayers)
        {
            ResetAgent(item);
        }
    }

    void FixedUpdate()
    {
        foreach (var item in allPlayers)
        {
            if (item.GetComponent<NavMeshAgent>().remainingDistance < 1f)
            {
                ResetAgent(item);
            }
        }
    }

    public void ResetAgent(GameObject agent)
    {
        GameObject goal = allGoals[Random.Range(0, allGoals.Length)];
        agent.GetComponent<NavMeshAgent>().SetDestination(goal.transform.position);
        agent.GetComponent<NavMeshAgent>().speed = Random.Range(3.5f, 8);
        agent.GetComponent<Animator>().SetFloat("speed", Random.Range(1f, 3f));
        agent.GetComponent<Animator>().SetFloat("time", Random.Range(0f, 1f));
    }
}
