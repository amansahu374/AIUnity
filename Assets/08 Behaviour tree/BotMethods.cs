using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Panda;
using UnityEngine.AI;

public class BotMethods : MonoBehaviour
{
    public Transform player;
    public float enemyRadius;
    public float attackRadius;
    public float rotSpeed;
    public Transform canon;
    public GameObject bullet;
    public float health = 10;

    NavMeshAgent agent;
    bool isPlayerFound = false;
    Vector3 dest;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [Task]
    public void PickRandomDestination()
    {
        dest = new Vector3(Random.Range(-50, 50), 1, Random.Range(-50, 50));
        NavMeshPath path = new NavMeshPath();

        agent.CalculatePath(dest, path);

        if(path.status == NavMeshPathStatus.PathInvalid)
            Task.current.Fail();
        else
        {
            agent.SetDestination(path.corners[path.corners.Length - 1]);
            Task.current.Succeed();
        }
    }

    [Task]
    public void MoveToDestination()
    {
        if(isPlayerFound)
            Task.current.Succeed();

        if (agent.remainingDistance < agent.stoppingDistance && !agent.pathPending)
            Task.current.Succeed();
    }

    [Task]
    public bool PlayerInRange()
    {
        Vector3 direction = player.position - transform.position;

        if (direction.magnitude < enemyRadius)
        {
            isPlayerFound = true;
            return true;
        }
        else
        {
            isPlayerFound = false;
            return false;
        }
    }

    [Task]
    public void TargetPlayer()
    {
        //Vector3 pos = player.position - transform.position;

        agent.SetDestination(player.position);

        Task.current.Succeed();
    }

    [Task]
    public void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        transform.rotation = Quaternion.Slerp
            (transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * rotSpeed);
        
        Task.current.Succeed();
    }

    [Task]
    public void AttackPlayer()
    {
        Vector3 direction = player.position - transform.position;

        if (direction.magnitude < attackRadius)
        {
            GameObject b = Instantiate(bullet, canon.transform.position, Quaternion.Euler(90, 0, 0));
            b.GetComponent<Rigidbody>().AddForce(canon.forward * 25, ForceMode.Impulse);
            Destroy(b, 2f);
        }
        Task.current.Succeed();
    }
    
    public void DecreaseHealth()
    {
        health--;

        if (health < 1)
        {
            Debug.Log("Player wins");
            Time.timeScale = 0;
        }
    }

    public void IncreaseHealth()
    {
        health++;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(dest, 1);
    }
}
