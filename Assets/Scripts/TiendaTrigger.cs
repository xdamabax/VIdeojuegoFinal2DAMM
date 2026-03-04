using TMPro;
using UnityEngine;

public class TiendaTrigger : MonoBehaviour
{
    public TiendaHUD tiendaHUD;
    public GameObject textoTienda; 
    public Texture2D cursorNormal;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            textoTienda.SetActive(true);
            tiendaHUD.MostrarBotonAbrir(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            textoTienda.SetActive(false);
            tiendaHUD.MostrarBotonAbrir(false);
            tiendaHUD.CerrarTienda();
            Cursor.SetCursor(cursorNormal, Vector2.zero, CursorMode.Auto);
        }
    }
}
