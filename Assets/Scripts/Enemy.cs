using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Vida")]
    public float vida = 100f;
    public TextMeshPro TxtVida;

    [Header("Ruta elegida")]
    public GameObject[] RutaElegida;
    private int puntoAhora = 0;

    [Header("Movimiento")]
    public float VelNormal = 2f;
    [Header("Sonido")]
    public AudioClip sonidoDaño;
    private AudioSource audioSource;


    void Update()
    {
        MoverPorRuta();
        audioSource = GetComponent<AudioSource>();
    }

    public void RecibirDaño(float cantidad)
    {
        vida -= cantidad;

        if (audioSource != null && sonidoDaño != null)
            audioSource.PlayOneShot(sonidoDaño);

        TxtVida.text = (vida/10)+"/4";

        if (vida <= 0)
        {
            GestorConstruccion.Instance.SumarDinero(1);
            FindObjectOfType<Spawner>().EnemigoMuerto();
            Destroy(gameObject);
        }
    }



    void MoverPorRuta()
    {
        if (RutaElegida == null || RutaElegida.Length == 0) return;

        Vector3 destino = RutaElegida[puntoAhora].transform.position;
        destino.y = transform.position.y;

        transform.position = Vector3.MoveTowards(
            transform.position,
            destino,
            VelNormal * Time.deltaTime
        );

        Vector3 dir = destino - transform.position;
        if (dir != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * 5f);
        }

        if (Vector3.Distance(transform.position, destino) < 0.05f)
        {
            if (puntoAhora == RutaElegida.Length - 1)
            {
                FindObjectOfType<Spawner>().JugadorDerrotado();
                Destroy(gameObject);
                return;
            }

            puntoAhora++;
        }
    }
}
