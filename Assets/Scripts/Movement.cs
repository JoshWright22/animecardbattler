using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int speed = 10;
        if (Input.GetKey("w"))
        {
            transform.position = transform.position + new Vector3(0, speed * Time.deltaTime, 0);
        }
        if (Input.GetKey("s"))
        {
            transform.position = transform.position + new Vector3(0, -1 * speed * Time.deltaTime, 0);
        }
        if (Input.GetKey("a"))
        {
            transform.position = transform.position + new Vector3(-1 * speed * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey("d"))
        {
            transform.position = transform.position + new Vector3(1 * speed * Time.deltaTime, 0, 0);
        }
    }
}
