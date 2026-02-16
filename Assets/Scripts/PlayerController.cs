using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Range(0, 60), SerializeField,
     Tooltip("Velocidad lineal del coche")]
    private float speed = 40f;
    [Range(0, 90), SerializeField,
     Tooltip("Velocidad de giro del coche")]
    public bool inicioJuego;
    private float turnspeed = 80f;
    private float horizontalInput;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (inicioJuego == true)
        {
            horizontalInput = Input.GetAxis("Horizontal");
            //this.transform.Translate(translation: speed * Time.deltaTime * Vector3.forward);
            this.transform.Rotate(eulers: turnspeed * Time.deltaTime * Vector3.up * horizontalInput);
            rb.AddForce(speed * Time.deltaTime, 0, 0);
        }

    }
}