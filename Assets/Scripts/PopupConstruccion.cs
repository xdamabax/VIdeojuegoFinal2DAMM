using UnityEngine;
using UnityEngine.EventSystems;

public class PopupConstruccion : MonoBehaviour
{
    public static PopupConstruccion Instance;

    private PuntoConstruccion puntoActual;
    private bool ignorarPrimerClick = false;

    void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (gameObject.activeSelf && Input.GetMouseButtonDown(0))
        {
            if (ignorarPrimerClick)
            {
                ignorarPrimerClick = false;
                return;
            }

            if (!EventSystem.current.IsPointerOverGameObject())
            {
                Cerrar();
                return;
            }
        }
    }

    public void Abrir(PuntoConstruccion punto, Vector3 posicionMundo)
    {
        puntoActual = punto;

        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        Vector3 posPantalla = Camera.main.WorldToScreenPoint(posicionMundo);

        RectTransform canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
        RectTransform rt = GetComponent<RectTransform>();

        Vector2 posCanvas;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            posPantalla,
            null,
            out posCanvas
        );

        posCanvas += new Vector2(200f, 200f);

        rt.anchoredPosition = posCanvas;

        ignorarPrimerClick = true;
    }

    public void Cerrar()
    {
        gameObject.SetActive(false);
    }

    public void SeleccionarTorreta(GameObject prefab)
    {
        GestorConstruccion.Instance.IntentarConstruir(puntoActual, prefab);
        Cerrar();
    }
}
