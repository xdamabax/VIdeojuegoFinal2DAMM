using UnityEngine;

public class ControlCharacter : MonoBehaviour
{
    public float velocidad = 6f;
    public float gravedad = 20f;

    private CharacterController controller;
    private Vector3 movimiento;

    [Header("Modelo visual")]
    public Transform modelo;

    [Header("Animación")]
    public Animator animator;
    public Texture2D cursorNormal;

    [Header("Pantallas Finales")]
    public GameObject PantallaGanar;
    public GameObject PantallaPerder;

    void Start()
    {
        Cursor.SetCursor(cursorNormal, Vector2.zero, CursorMode.Auto);
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Mover();
        AplicarMovimiento();
        ActualizarAnimacion();
    }

    private void Mover()
    {
        float velY = movimiento.y;

        //Input
        Vector3 input = new Vector3(
            Input.GetAxisRaw("Horizontal"),
            0,
            Input.GetAxisRaw("Vertical")
        ).normalized;

        //Movimiento
        movimiento = input * velocidad;
        movimiento.y = velY;

        //Rotacion
        if (input.magnitude > 0)
        {
            modelo.rotation = Quaternion.LookRotation(input);
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            Time.timeScale = 0f;
            PantallaGanar.SetActive(true);

        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            Time.timeScale = 0f;
            PantallaPerder.SetActive(false);
        }
    }

    private void AplicarMovimiento()
    {
        movimiento.y -= gravedad * Time.deltaTime;
        controller.Move(movimiento * Time.deltaTime);
    }

    private void ActualizarAnimacion()
    {
        Vector3 plano = new Vector3(movimiento.x, 0, movimiento.z);
        float speed = plano.magnitude / velocidad;

        animator.SetFloat("Velocidad", speed);
    }
}
