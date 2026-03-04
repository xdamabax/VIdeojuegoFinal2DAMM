using UnityEngine;

public class TextoFlotante : MonoBehaviour
{
    public float velocidad = 20f;
    public float duracion = 1f;

    void Start()
    {
        Destroy(gameObject, duracion);
    }

    void Update()
    {
        transform.Translate(Vector3.up * velocidad * Time.deltaTime);
    }
}
