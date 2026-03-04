using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class IntroManager : MonoBehaviour
{
    [Header("Elementos de la intro")]
    public CanvasGroup textoIntro;
    public CanvasGroup[] imagenes;
    public AudioClip[] sonidos;
    public AudioSource audioSource;

    [Header("Tiempos")]
    public float tiempoFade = 1f;
    public float tiempoVisible = 2f;

    void Start()
    {
        StartCoroutine(SecuenciaIntro());
    }

    IEnumerator SecuenciaIntro()
    {
        // 1) Texto introductorio
        yield return StartCoroutine(FadeIn(textoIntro));
        yield return new WaitForSeconds(tiempoVisible);
        yield return StartCoroutine(FadeOut(textoIntro));

        // 2) Imágenes una por una
        for (int i = 0; i < imagenes.Length; i++)
        {
            yield return StartCoroutine(FadeIn(imagenes[i]));

            if (i < sonidos.Length && sonidos[i] != null)
                audioSource.PlayOneShot(sonidos[i]);

            yield return new WaitForSeconds(tiempoVisible);

            yield return StartCoroutine(FadeOut(imagenes[i]));
        }

        // 3) Cargar escena principal
        SceneManager.LoadScene("EscenaPrincipal");
    }

    IEnumerator FadeIn(CanvasGroup cg)
    {
        cg.gameObject.SetActive(true);
        float t = 0;

        while (t < tiempoFade)
        {
            t += Time.deltaTime;
            cg.alpha = t / tiempoFade;
            yield return null;
        }

        cg.alpha = 1;
    }

    IEnumerator FadeOut(CanvasGroup cg)
    {
        float t = 0;

        while (t < tiempoFade)
        {
            t += Time.deltaTime;
            cg.alpha = 1 - (t / tiempoFade);
            yield return null;
        }

        cg.alpha = 0;
        cg.gameObject.SetActive(false);
    }
}
