using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowThroughAStar : MonoBehaviour {

    public WpManager wpManager;
    public float speed;
    public float rotationSpeed;
    public float accuracy;

    private int index = 0;
    private Graph graph;
    private GameObject[] allNodes;
    private GameObject currentNode;
    private Transform goal;

	// Use this for initialization
	void Start () {
        graph = wpManager.graph;
        allNodes = wpManager.allNodes;
        currentNode = wpManager.allNodes[0];
    }
	
	// Update is called once per frame
	void Update () {
		
	}


    public void GotoGoal(GameObject node)
    {
        foreach (var item in wpManager.allNodes)
        {
            if(node.name == item.name)
            {
                graph.AStar(currentNode, item);
                index = 0;
                return;
            }
        }
    }
    
    private void FixedUpdate()
    {
        if (graph.getPathLength() == 0 || index == graph.getPathLength())
            return;

        currentNode = graph.getPathPoint(index);

        if (Vector3.Distance(currentNode.transform.position, transform.position) < accuracy)
            index++;

        if (index < graph.getPathLength())
        {
            goal = graph.getPathPoint(index).transform;
            Vector3 look = new Vector3(goal.position.x, transform.position.y, goal.position.z);
            Vector3 direction = look - transform.position;

            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * rotationSpeed);
            transform.Translate(0, 0, speed * Time.deltaTime);
        }

    }
}
