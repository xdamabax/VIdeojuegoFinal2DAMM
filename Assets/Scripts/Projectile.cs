using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float velocidad = 10f;
    public float daño = 10f;
    public float tiempoVida = 3f;

    private Vector3 direccion;

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    public void SetDireccion(Vector3 dir)
    {
        direccion = dir.normalized;
    }

    void Update()
    {
        transform.position += direccion * velocidad * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        Enemy enemigo = other.GetComponent<Enemy>();

        if (enemigo != null)
        {
            enemigo.RecibirDaño(daño);
            Destroy(gameObject);
        }
    }
}
