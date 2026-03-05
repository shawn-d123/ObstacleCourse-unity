using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dropper : MonoBehaviour
{

    MeshRenderer rendered;
    Rigidbody rigidbody;
    [SerializeField] float timetowait = 5f;


    // Start is called before the first frame update
    void Start()
    {
        rendered = GetComponent<MeshRenderer>();
        rigidbody = GetComponent<Rigidbody>();


        GetComponent<Renderer>().enabled = false;
        rigidbody.useGravity = false;

    }

    // Update is called once per frame
    void Update()
    {
        if( Time.time > timetowait)
        {
            GetComponent<Renderer>().enabled = true;
            rigidbody.useGravity = true;
            
        }
    }

}
