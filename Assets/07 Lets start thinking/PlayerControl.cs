using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public Transform canon;
    public GameObject bullet;
    public float speed;
    public float rotation;
    public float health = 10;

    private float charge = 0;
    
    void Update()
    {
        charge += Time.deltaTime;

        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(0, 0, Time.deltaTime * speed);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(0, 0, -Time.deltaTime * speed);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(transform.up, -rotation);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(transform.up, rotation);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (charge < 1)
                return;

            GameObject b = Instantiate(bullet, canon.transform.position, Quaternion.Euler(90,0,0));
            b.GetComponent<Rigidbody>().AddForce(canon.forward * 5, ForceMode.Impulse);
        }
    }

    public void DecreaseHealth()
    {
        health--;

        if (health < 1)
        {
            Debug.Log("Bot wins");
            Time.timeScale = 0;
        }
    }
}
