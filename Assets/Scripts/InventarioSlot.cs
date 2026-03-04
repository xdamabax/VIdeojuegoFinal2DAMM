using UnityEngine;
using UnityEngine.UI;

public class InventarioSlot : MonoBehaviour
{
    public Image icono;

    public bool EstaVacio => icono.sprite == null;

    public void SetItem(Sprite sprite)
    {
        icono.sprite = sprite;
        icono.enabled = true;
    }

}
