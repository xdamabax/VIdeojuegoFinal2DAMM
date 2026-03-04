using UnityEngine;

public class GestorConstruccion : MonoBehaviour
{
    public static GestorConstruccion Instance;

    public int dinero = 100;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        HUDMonedas.Instance.ActualizarMonedas(dinero);
    }

    public void IntentarConstruir(PuntoConstruccion punto, GameObject prefab)
    {
        TorretaInfo info = prefab.GetComponent<TorretaInfo>();

        if (dinero < info.coste)
        {
            Debug.Log("No tienes suficiente dinero");
            return;
        }

        dinero -= info.coste;
        HUDMonedas.Instance.ActualizarMonedas(dinero);

        punto.ConstruirTorreta(prefab);
    }


    public void SumarDinero(int cantidad)
    {
        dinero += cantidad;
        HUDMonedas.Instance.ActualizarMonedas(dinero);
        HUDMonedas.Instance.MostrarMasUno();
    }


}
