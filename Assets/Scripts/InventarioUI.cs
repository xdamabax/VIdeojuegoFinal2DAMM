using UnityEngine;

public class InventarioUI : MonoBehaviour
{
    public InventarioSlot[] slots;

    public void AñadirObjeto(Sprite icono)
    {
        foreach (var slot in slots)
        {
            if (slot.EstaVacio)
            {
                slot.SetItem(icono);
                return;
            }
        }

        Debug.Log("Inventario lleno");
    }
}
