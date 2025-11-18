using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlockManager : MonoBehaviour
{
    public int flockSize = 20;
    public GameObject characterPrefab;

    [Range(.5f,5f)]
    public float speed;

    public Vector3 bound;
    [Range(1f, 15f)]
    public float fishRadius = 10;
    [Range(1f, 10f)]
    public float fishNeighbourDistance = 1;
    [Range(1f, 5f)]
    public float fishRotationSpeed = 2;

    public GameObject[] allFish;
    public Vector3 goal;

    void Start()
    {
        GameObject parent = new GameObject();
        allFish = new GameObject[flockSize];
        for (int i = 0; i < flockSize; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-bound.x / 2, bound.x / 2), Random.Range(-bound.y / 2, bound.y / 2), Random.Range(-bound.z / 2, bound.z / 2));
            GameObject fish = Instantiate(characterPrefab, pos, Quaternion.identity, parent.transform);
            fish.GetComponent<Flock>().speed = Random.Range(.5f, speed);
            fish.GetComponent<Flock>().manager = this;
            allFish[i] = fish;
        }
    }
    private void Update()
    {
        if(Random.Range(0,100) < 1)
            goal = new Vector3(Random.Range(-bound.x / 2, bound.x / 2), Random.Range(-bound.y / 2, bound.y / 2), Random.Range(-bound.z / 2, bound.z / 2));
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, bound);
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(goal, .5f);
    }
}
