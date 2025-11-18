using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropStinkBomb : MonoBehaviour
{
    public GameObject bomb;
    public Queue<GameObject> bombs = new Queue<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DestroyBomb());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray= Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if(Physics.Raycast(ray,out hit))
            {
                bombs.Enqueue(Instantiate(bomb, hit.point, hit.transform.rotation));
                GetComponent<Flee>().BombDropped(hit.point);
                //Debug.DrawLine(hit.point, hit.point -
                  //  new Vector3(hit.point.x - 10, 0, hit.point.z - 10), Color.red, 3f);
            }
        }
    }

    void OnDrawGizmos()
    {
        foreach (var item in bombs)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(item.transform.position, GetComponent<Flee>().detectionRadius);

        }

    }

    IEnumerator DestroyBomb()
    {
        int timer = 0;
        while (true)
        {
            if (bombs.Count > 0)
            {
                if (timer > 0)
                {
                    Destroy(bombs.Dequeue());
                    timer = 0;
                }
                else
                    timer++;
            }
            else
                timer = 0;

            yield return new WaitForSeconds(1f);
        }
    }
}
