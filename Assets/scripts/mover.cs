using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mover : MonoBehaviour
{
    [SerializeField]float movespeed = 10f;
    // Start is called before the first frame update
    void Start()
    {
        printistruction();
    }

    // Update is called once per frame
    void Update()
    {
        moveplayer();
        
    }

    void printistruction() 
    {
        Debug.Log("Welcome to the game");
        Debug.Log("Move your player with WASD or arro keys");
        Debug.Log("Don't hit the walls!");

    }

    void moveplayer()
    {
        float xvalue = Input.GetAxis("Horizontal") * Time.deltaTime * movespeed;
        float zvalue = Input.GetAxis("Vertical") * Time.deltaTime * movespeed;

        transform.Translate(xvalue, 0, zvalue); 
    }

} 

