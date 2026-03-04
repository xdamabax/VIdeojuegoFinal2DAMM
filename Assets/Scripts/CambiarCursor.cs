using UnityEngine;
using UnityEngine.EventSystems;

public class CambiarCursor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Texture2D cursorHover;
    public Texture2D cursorNormal;

    public void OnPointerEnter(PointerEventData eventData)
    {
        Cursor.SetCursor(cursorHover, Vector2.zero, CursorMode.Auto);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Cursor.SetCursor(cursorNormal, Vector2.zero, CursorMode.Auto);
    }
}
