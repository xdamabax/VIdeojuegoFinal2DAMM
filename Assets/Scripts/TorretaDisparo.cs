using UnityEngine;

public class TorretaDisparo : MonoBehaviour
{
    [Header("Stats")]
    public float rango = 6f;
    public float cadencia = 1f;
    public float velocidadGiro = 5f;
    public float margenAlineacion = 5f;

    [Header("Referencias")]
    public Transform puntoDisparo;
    public GameObject prefabProyectil;

    [Header("Corrección de modelo")]
    public Vector3 offsetRotacion = Vector3.zero;
    [Header("Sonido")]
    public AudioClip sonidoDisparo;
    private AudioSource audioSource;

    private float tiempoDisparo = 0f;

    // Rotación inicial para volver cuando no hay enemigos
    private Quaternion rotacionInicial;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rotacionInicial = transform.rotation;
    }

    void Update()
    {
        tiempoDisparo -= Time.deltaTime;

        Enemy objetivo = BuscarObjetivo();

        if (objetivo == null)
        {
            // Volver a la rotación inicial
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                rotacionInicial,
                Time.deltaTime * velocidadGiro
            );
            return;
        }

        // Dirección hacia el enemigo
        Vector3 dir = objetivo.transform.position - transform.position;
        dir.y = 0;

        // Rotación corregida con offset
        Quaternion rotObjetivo = Quaternion.LookRotation(dir) * Quaternion.Euler(offsetRotacion);

        // Girar hacia el enemigo
        transform.rotation = Quaternion.Lerp(transform.rotation, rotObjetivo, Time.deltaTime * velocidadGiro);

        // Comprobar si ya está alineada
        float diferencia = Quaternion.Angle(transform.rotation, rotObjetivo);

        if (diferencia <= margenAlineacion && tiempoDisparo <= 0f)
        {
            Disparar();
            tiempoDisparo = 1f / cadencia;
        }
    }

    Enemy BuscarObjetivo()
    {
        Enemy[] enemigos = FindObjectsOfType<Enemy>();
        Enemy mejor = null;
        float menorDistancia = Mathf.Infinity;

        foreach (Enemy e in enemigos)
        {
            float d = Vector3.Distance(transform.position, e.transform.position);
            if (d < rango && d < menorDistancia)
            {
                menorDistancia = d;
                mejor = e;
            }
        }

        return mejor;
    }

    void Disparar()
    {
        GameObject bala = Instantiate(prefabProyectil, puntoDisparo.position, puntoDisparo.rotation);
        bala.GetComponent<Projectile>().SetDireccion(puntoDisparo.forward);

        audioSource.PlayOneShot(sonidoDisparo);
    }

}
