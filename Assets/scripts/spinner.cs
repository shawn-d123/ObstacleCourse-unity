using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spinner : MonoBehaviour
{
    [SerializeField] float xangle = 0;
    [SerializeField] float yangle = 0;
    [SerializeField] float zangle = 0;

       void Update()
    {
        transform.Rotate(xangle,yangle,zangle);
    }
}
