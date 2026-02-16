using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VObstacles : MonoBehaviour
{
    [Tooltip("Velocidad lineal de los autos obstaculo")]
    public float VOSpeed = 25f;
    public GameObject carGO;
    public Car carScript;
    public bool inicioJogo = false;


    private void Start()
    {
        carGO = GameObject.Find("Car Player");
        carScript = carGO.GetComponent<Car>();
    }
    void InicioJuego()
    {
        if (carScript.inicioJuego == true)
        {
            inicioJogo = true;
        }

    }

    void Update()
    {
        InicioJuego();
        if (inicioJogo == true)
        {
            //this.transform.Translate(translation: VOSpeed * Time.deltaTime * Vector3.back);
            // Encuentra todos los Rigidbody dentro del Parent (sin importar la profundidad)
            Rigidbody[] rigidbodies = GetComponentsInChildren<Rigidbody>();

            foreach (Rigidbody rb in rigidbodies)
            {
                // Aplicar fuerza en la dirección adelante del objeto (su propio eje Z)
                rb.AddForce(rb.transform.forward * VOSpeed * Time.deltaTime, ForceMode.Acceleration);
            }
        }
    }
}