using System;
using System.Windows.Input;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public int FlapStrength;
    public LogicScript Logic;
    private bool isFishAlive = true;

    // Start is called before the first frame update
    void Start()
    {
        Logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isFishAlive)
        {
            myRigidbody.velocity = Vector2.up * FlapStrength;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isFishAlive = false;
        Logic.GameOver();
    }
}
