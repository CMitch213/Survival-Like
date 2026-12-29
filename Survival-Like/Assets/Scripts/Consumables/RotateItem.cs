using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateItem : MonoBehaviour
{
    public float rotateY;
    public float rotateX;
    public float rotateZ;

    void FixedUpdate()
    {
        //Spin it
        transform.Rotate(new Vector3(rotateX, rotateY, rotateZ));
    }
}
