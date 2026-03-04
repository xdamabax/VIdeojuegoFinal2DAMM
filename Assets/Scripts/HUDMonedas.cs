using UnityEngine;
using TMPro;

public class HUDMonedas : MonoBehaviour
{
    public static HUDMonedas Instance;

    public TextMeshProUGUI textoMonedas;

    public GameObject prefabMasUno;
    public Transform contenedorUI;

    void Awake()
    {
        Instance = this;
    }

    public void ActualizarMonedas(int cantidad)
    {
        textoMonedas.text = cantidad.ToString();
    }

    public void MostrarMasUno()
    {
        Vector3 pos = textoMonedas.transform.position - new Vector3(-80f, 30f, 0);
        Instantiate(prefabMasUno, pos, Quaternion.identity, contenedorUI);
    }
}

