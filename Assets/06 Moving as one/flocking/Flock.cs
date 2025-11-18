using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flock : MonoBehaviour
{
    public float speed;
    public FlockManager manager;
    
    void FixedUpdate()
    {
        Bounds b = new Bounds(manager.transform.position, manager.bound);

        RaycastHit hit = new RaycastHit();
        Vector3 direction = Vector3.zero;
        
        if(!b.Contains(transform.position) ||
            Physics.Raycast(transform.position, transform.forward * 5, out hit))
        {
            if (!b.Contains(transform.position))
                direction = manager.goal - transform.position;
            else
                direction = Vector3.Reflect(transform.forward, hit.normal);
            
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction),
                    manager.fishRotationSpeed * Time.deltaTime);
        }else
            ApplyRules();

        transform.Translate(0, 0, Time.deltaTime * speed);
    }
    
    public void ApplyRules()
    {
        Vector3 avgCentre = Vector3.zero;
        Vector3 avgAvoidance = Vector3.zero;
        float avgSpeed = 0.01f;
        int groupSize = 0;
        float neighDistance = 0;

        foreach (var item in manager.allFish)
        {
            if(item != gameObject)
            {
                neighDistance = Vector3.Distance(transform.position, item.transform.position);
                if(neighDistance < manager.fishRadius)
                {
                    avgCentre = item.transform.position;
                    groupSize++;

                    if(neighDistance < manager.fishNeighbourDistance)
                    {
                        //vector away from the neighbour
                        avgAvoidance += transform.position - item.transform.position;
                    }

                    avgSpeed += item.GetComponent<Flock>().speed;
                }
            }
        }

        if(groupSize > 0)
        {
            avgCentre = avgCentre / groupSize + (manager.goal - transform.position);
            avgSpeed /= groupSize;

            Vector3 direction = (avgCentre + avgAvoidance) - transform.position;
            if (direction != Vector3.zero)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction),
                    manager.fishRotationSpeed *Time.deltaTime);
        }
    }

    private void OnDrawGizmos()
    {
       // Gizmos.color = Color.blue;
        //Gizmos.DrawWireSphere(transform.position, manager.fishRadius);
    }
}
