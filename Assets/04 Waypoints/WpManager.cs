using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Link
{
    public enum PathDirection { oneway, bothway}
    public GameObject node1;
    public GameObject node2;
    public PathDirection diection;
} 

public class WpManager : MonoBehaviour {
    
    public GameObject[] allNodes;
    public Link[] allEdges;
    public Graph graph = new Graph();


	// Use this for initialization
	void Start () {
        if (allNodes.Length > 0) {

            foreach (var item in allNodes)
                graph.AddNode(item);

            foreach (var item in allEdges)
            {
                graph.AddEdge(item.node1, item.node2);

                if(item.diection == Link.PathDirection.bothway)
                    graph.AddEdge(item.node2, item.node1);
            }
        }
	}
	
	// Update is called once per frame
	void Update () {
        graph.debugDraw();
	}
}
