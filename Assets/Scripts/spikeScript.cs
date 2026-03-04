using UnityEngine;

public class SpikeScript : MonoBehaviour
{
    public float daño = 10f;

    private void OnTriggerEnter(Collider other)
    {
        Enemy enemigo = other.GetComponent<Enemy>();

        if (enemigo != null)
        {
            enemigo.RecibirDaño(daño);
        }
    }
}
