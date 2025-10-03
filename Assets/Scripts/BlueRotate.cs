using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlueRotate : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] float Speed = 30.0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //transform.Rotate(0f, 0f, 60f * Time.deltaTime);
        rb.angularVelocity = Speed;
    }
}
