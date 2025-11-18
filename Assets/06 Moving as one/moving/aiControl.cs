using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class aiControl : MonoBehaviour
{
    public GameObject[] allPlayers;
    public GameObject[] allGoals;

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
            if (item.GetComponent<NavMeshAgent>().remainingDistance < 1)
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
