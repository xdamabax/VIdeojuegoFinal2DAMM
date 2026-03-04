using UnityEngine;

public class TiendaHUD : MonoBehaviour
{
    public GameObject panelTienda;
    public GameObject botonAbrirTienda;

    public InventarioUI inventario;

    public Sprite iconoTorreta1;
    public Sprite iconoTorreta2;
    public Sprite iconoTorreta3;

    private bool tiendaAbierta = false;

    void Start()
    {
        panelTienda.SetActive(false);
        botonAbrirTienda.SetActive(false);
    }

    public void MostrarBotonAbrir(bool mostrar)
    {
        botonAbrirTienda.SetActive(mostrar);
    }

    public void ToggleTienda()
    {
        tiendaAbierta = !tiendaAbierta;
        panelTienda.SetActive(tiendaAbierta);
    }

    public void CerrarTienda()
    {
        tiendaAbierta = false;
        panelTienda.SetActive(false);
    }

    public void ComprarTorreta1()
    {
        inventario.AñadirObjeto(iconoTorreta1);
        Debug.Log("Has comprado torreta 1");
    }

    public void ComprarTorreta2()
    {
        inventario.AñadirObjeto(iconoTorreta2);
        Debug.Log("Has comprado torreta 2");
    }

    public void ComprarTorreta3()
    {
        inventario.AñadirObjeto(iconoTorreta3);
        Debug.Log("Has comprado torreta 3");
    }
}
