using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuentaAtras : MonoBehaviour
{
    public GameObject semaforoGO;
    public GameObject cuentaAtrasGO;
    public Material semaforoComp;
    public GameObject carGO;
    public Car carScript;
    public GameObject cTRLCar;
    void Start()
    {
        InicioComponentes();
    }

    void InicioComponentes()
    {
        cuentaAtrasGO = GameObject.Find("CuentaAtras");

        semaforoGO = GameObject.Find("Semaforo");
        Renderer semafororenderer = semaforoGO.GetComponent<Renderer>();
        semaforoComp = semafororenderer.material;

        carGO = GameObject.Find("Car Player");
        carScript = carGO.GetComponent<Car>();
        cTRLCar = GameObject.Find("CTRLcar");   

        InicioCuentaAtras();
    }

    void InicioCuentaAtras ()
    {
        StartCoroutine(Contando());
    }

    private IEnumerator Contando ()
    {
        cTRLCar.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(1);

        semaforoComp.color = Color.red;
        this.gameObject.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds (1);

        semaforoComp.color = Color.yellow;
        this.gameObject.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds (1);

        semaforoComp.color = Color.green;
        carScript.inicioJuego = true;
        carGO.gameObject.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds (2);

        cuentaAtrasGO.SetActive (false);
    }
}
