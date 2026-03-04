using UnityEngine;

public class PuntoConstruccion : MonoBehaviour
{
    public bool ocupado = false;
    public GameObject torretaActual;

    public Transform jugador;
    public float distanciaMinima = 5f;

    void OnMouseDown()
    {
        if (jugador == null)
        {
            Debug.LogError("Jugador no asignado en " + gameObject.name);
            return;
        }

        float distancia = Vector3.Distance(jugador.position, transform.position);
        if (distancia > distanciaMinima) return;

        if (!ocupado)
        {
            PopupConstruccion.Instance.Abrir(this, transform.position);
        }
    }

    public void ConstruirTorreta(GameObject prefab)
    {
        if (ocupado) return;

        torretaActual = Instantiate(prefab, transform.position, Quaternion.identity);
        torretaActual.transform.position += torretaActual.transform.right * 0.3f;

        ocupado = true;
    }
}
