using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    [SerializeField,Range(0, 100),
     Tooltip("Velocidad lineal del coche")]
    float speed = 20f;
    [Range(0, 90), SerializeField,
     Tooltip("Velocidad de giro del coche")]
    public bool inicioJuego = false;
    float turnspeed = 80f;
    float horizontalInput;
    [SerializeField] float velocidadMaxima = 4f;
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
            rb.AddForce(transform.forward * speed * Time.deltaTime * 100, ForceMode.Acceleration);            
            if (rb.velocity.magnitude > velocidadMaxima)
            {
                rb.velocity = rb.velocity.normalized * velocidadMaxima;
            }
        }

    }
}