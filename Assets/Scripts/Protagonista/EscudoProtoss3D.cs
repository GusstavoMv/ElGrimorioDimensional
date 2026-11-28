using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EscudoProtoss3D : MonoBehaviour
{
    [Header("Escudo Protoss (Recarga 5s al romperse)")]
    [SerializeField] private int cargasMaximas = 2;
    [SerializeField] private float tiempoRecargaAlRomperse = 5f;

    [Header("Cápsula 3D")]
    [SerializeField] private GameObject capsulaEscudo3D;
    [SerializeField] private float duracionCapsulaAlGolpe = 0.35f;

    [Header("Corazón Celeste UI (Solo visible al recibir daño)")]
    [SerializeField] private Image corazonEscudoUI;
    [SerializeField] private float alphaAlRecibirDanio = 0.65f; // Transparente/tenue al mostrarse
    [SerializeField] private float tiempoVisibleCorazon = 1.5f;

    private int cargasActuales;
    private bool estaRecargando;
    private Coroutine rutinaCapsula;
    private Coroutine rutinaCorazon;
    private Coroutine rutinaRecarga;

    private void Awake()
    {
        cargasActuales = cargasMaximas;
        estaRecargando = false;

        if (capsulaEscudo3D != null)
            capsulaEscudo3D.SetActive(false);

        if (corazonEscudoUI != null)
            corazonEscudoUI.gameObject.SetActive(false); // No aparece si no recibes daño
    }

    /// <summary>
    /// Llama a este método cuando el jugador recibe un ataque.
    /// Devuelve true si el escudo absorbió el golpe (no resta corazón rosado).
    /// Devuelve false si no había escudo activo y el daño debe ir a los corazones rosados.
    /// </summary>
    public bool AbsorberAtaque(int costo = 1)
    {
        // Mostrar corazón celeste transparente SOLO al recibir daño
        MostrarCorazonAlGolpe();

        if (estaRecargando || cargasActuales <= 0)
            return false;

        cargasActuales = Mathf.Max(0, cargasActuales - costo);
        MostrarCapsula3D();

        if (cargasActuales <= 0)
        {
            if (rutinaRecarga != null) StopCoroutine(rutinaRecarga);
            rutinaRecarga = StartCoroutine(RecargarTrasCincoSegundos());
        }

        return true;
    }

    private void MostrarCapsula3D()
    {
        if (capsulaEscudo3D == null) return;
        if (rutinaCapsula != null) StopCoroutine(rutinaCapsula);
        rutinaCapsula = StartCoroutine(CapsulaRoutine());
    }

    private IEnumerator CapsulaRoutine()
    {
        capsulaEscudo3D.SetActive(true);
        yield return new WaitForSeconds(duracionCapsulaAlGolpe);
        capsulaEscudo3D.SetActive(false);
    }

    private void MostrarCorazonAlGolpe()
    {
        if (corazonEscudoUI == null) return;
        if (rutinaCorazon != null) StopCoroutine(rutinaCorazon);
        rutinaCorazon = StartCoroutine(CorazonRoutine());
    }

    private IEnumerator CorazonRoutine()
    {
        Color c = corazonEscudoUI.color;
        c.a = alphaAlRecibirDanio;
        corazonEscudoUI.color = c;
        corazonEscudoUI.gameObject.SetActive(true);

        yield return new WaitForSeconds(tiempoVisibleCorazon);

        corazonEscudoUI.gameObject.SetActive(false);
    }

    private IEnumerator RecargarTrasCincoSegundos()
    {
        estaRecargando = true;
        yield return new WaitForSeconds(tiempoRecargaAlRomperse);
        cargasActuales = cargasMaximas;
        estaRecargando = false;
    }
}