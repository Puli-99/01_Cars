using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstaclesDestroyer : MonoBehaviour
{    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision != null)
        {
           Destroy(collision.gameObject);
        }
    }
}
