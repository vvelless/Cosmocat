using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMoveScrip : MonoBehaviour
{

    public float MoveSpeed;
    public float DeadArea = -15;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * MoveSpeed * Time.deltaTime;
        if (transform.position.x < DeadArea)
        {
            Debug.Log("Pipe deleted");
            Destroy(gameObject);
        }
    }
}
