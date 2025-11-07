using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Matar : MonoBehaviour
{
    public GameObject Explosão;

    public void Morrer()
    {
        Instantiate(Explosão, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision){
    if (collision.gameObject.CompareTag("Felpudo"))
            {
            collision.gameObject.GetComponent<FelpudoScript>().tomarDano(1);
            Destroy(gameObject);
        }
}
}
