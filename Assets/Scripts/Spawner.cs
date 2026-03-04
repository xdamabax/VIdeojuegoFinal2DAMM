using UnityEngine;
using TMPro;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("Prefab del enemigo")]
    public GameObject enemyPrefab;

    [Header("Rutas (3 rutas con 3 puntos cada una)")]
    public GameObject[] Ruta1;
    public GameObject[] Ruta2;
    public GameObject[] Ruta3;

    [Header("HUD")]
    public TextMeshProUGUI txtEnemigosVivos;
    public TextMeshProUGUI txtOleada;
    public TextMeshProUGUI txtOleadaGrande;

    [Header("Pantallas")]
    public GameObject panelVictoria;
    public GameObject panelDerrota;

    [Header("Sonido")]
    public AudioClip sonidoNuevaOleada;

    private int oleadaActual = 1;
    private int enemigosPorOleada = 2;
    private int enemigosVivos = 0;

    private float tiempoEntreSpawns = 5f;
    private float tiempoSiguienteSpawn = 0f;

    private bool oleadaActiva = false;
    private bool preparandoOleada = false;

    void Start()
    {
        ActualizarHUD();
        StartCoroutine(PrepararOleada());
    }

    void Update()
    {
        if (!oleadaActiva) return;

        if (enemigosVivos < 5 && enemigosPorOleada > 0 && Time.time >= tiempoSiguienteSpawn)
        {
            SpawnEnemigo();
            tiempoSiguienteSpawn = Time.time + tiempoEntreSpawns;
        }
    }

    IEnumerator PrepararOleada()
    {
        preparandoOleada = true;
        oleadaActiva = false;

        if (oleadaActual > 10)
        {
            panelVictoria.SetActive(true);
            Time.timeScale = 0f;
            yield break;
        }

        txtOleadaGrande.gameObject.SetActive(true);
        txtOleadaGrande.text = "OLEADA " + oleadaActual;

        AudioSource.PlayClipAtPoint(sonidoNuevaOleada, transform.position);

        float duracion = sonidoNuevaOleada.length;

        yield return StartCoroutine(FadeTexto(txtOleadaGrande, 0f, 1f, 10f));

        float tiempoVisible = duracion - 10f - 4f;
        if (tiempoVisible > 0)
            yield return new WaitForSeconds(tiempoVisible);

        yield return StartCoroutine(FadeTexto(txtOleadaGrande, 1f, 0f, 4f));

        txtOleadaGrande.gameObject.SetActive(false);

        IniciarOleada();
    }

    void IniciarOleada()
    {
        enemigosVivos = 0;
        enemigosPorOleada = 2 * oleadaActual;

        tiempoEntreSpawns = CalcularTiempoEntreSpawns(oleadaActual);

        oleadaActiva = true;
        preparandoOleada = false;

        ActualizarHUD();
    }

    void SpawnEnemigo()
    {
        GameObject enemigo = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        Enemy script = enemigo.GetComponent<Enemy>();

        int r = Random.Range(0, 3);
        if (r == 0) script.RutaElegida = Ruta1;
        if (r == 1) script.RutaElegida = Ruta2;
        if (r == 2) script.RutaElegida = Ruta3;

        enemigosVivos++;
        enemigosPorOleada--;

        ActualizarHUD();
    }

    public void EnemigoMuerto()
    {
        if (!oleadaActiva) return;

        enemigosVivos--;
        ActualizarHUD();

        if (enemigosVivos <= 0 && enemigosPorOleada <= 0)
        {
            oleadaActiva = false;
            oleadaActual++;
            StartCoroutine(PrepararOleada());
        }
    }

    public void JugadorDerrotado()
    {
        oleadaActiva = false;
        panelDerrota.SetActive(true);
        Time.timeScale = 0f;
    }

    void ActualizarHUD()
    {
        txtEnemigosVivos.text = "Zombies Vivos: " + enemigosVivos;
        txtOleada.text = "Oleada: " + oleadaActual;
    }

    IEnumerator FadeTexto(TextMeshProUGUI texto, float inicio, float fin, float duracion)
    {
        float tiempo = 0f;
        Color c = texto.color;

        while (tiempo < duracion)
        {
            float t = tiempo / duracion;
            c.a = Mathf.Lerp(inicio, fin, t);
            texto.color = c;

            tiempo += Time.deltaTime;
            yield return null;
        }

        c.a = fin;
        texto.color = c;
    }

    float CalcularTiempoEntreSpawns(int oleada)
    {
        return Mathf.Max(1f, 11f - oleada);
    }

}
