using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Piezas")]
    public int piezasTotales = 10;
    public TextMeshProUGUI textoPiezas;

    [Header("Vidas")]
    public int vidasMaximas = 3;
    public Sprite spriteCorazon;
    public Transform contenedorVidas;
    public float tamanoCorazon = 60f;

    [Header("Escudo Protoss (5s al romperse)")]
    public int cargasEscudoMaximas = 2;
    public float tiempoRecargaEscudo = 5f;
    public Image corazonEscudoCeleste; // Tu objeto Escudo dentro de Vidas
    [Range(0f, 1f)] public float alphaEscudoAlGolpe = 0.2f; // Transparente como corazones gastados
    public float duracionVisibleCorazonEscudo = 1.5f;
    public GameObject capsulaEscudo3D; // Tu EscudoCapsula3D hijo de Muryotaisu
    public float duracionCapsula3D = 0.35f;

    private int piezas;
    private int vidas;
    private int cargasEscudo;
    private bool escudoRecargando;
    private readonly List<Image> corazones = new List<Image>();

    private Coroutine rutinaCorazonEscudo;
    private Coroutine rutinaCapsula3D;
    private Coroutine rutinaRecargaEscudo;

    void Awake()
    {
        Instance = this;
        cargasEscudo = cargasEscudoMaximas;
        escudoRecargando = false;

        if (capsulaEscudo3D != null)
            capsulaEscudo3D.SetActive(false);

        if (corazonEscudoCeleste != null)
            corazonEscudoCeleste.gameObject.SetActive(false); // Oculto cuando no recibes daño
    }

    void Start()
    {
        vidas = vidasMaximas;
        CrearCorazones();
        ActualizarUI();
    }

    void CrearCorazones()
    {
        for (int i = 0; i < vidasMaximas; i++)
        {
            GameObject go = new GameObject("Corazon " + i, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(contenedorVidas, false);
            Image img = go.GetComponent<Image>();
            img.sprite = spriteCorazon;
            img.preserveAspect = true;
            img.rectTransform.sizeDelta = new Vector2(tamanoCorazon, tamanoCorazon);
            corazones.Add(img);
        }
    }

    public void AgregarPieza()
    {
        piezas++;
        ActualizarUI();
        if (piezas >= piezasTotales)
            Debug.Log("¡Todas las piezas recogidas!");
    }

    public void PerderVida()
    {
        if (vidas <= 0) return;

        // Mostrar corazón celeste transparente SOLO al recibir daño
        MostrarCorazonEscudoTransparente();

        // 1. Si el escudo tiene cargas y no está recargando, absorbe el golpe y NO resta corazón rosado
        if (!escudoRecargando && cargasEscudo > 0)
        {
            cargasEscudo--;
            MostrarCapsula3D();

            if (cargasEscudo <= 0)
            {
                if (rutinaRecargaEscudo != null) StopCoroutine(rutinaRecargaEscudo);
                rutinaRecargaEscudo = StartCoroutine(RecargarEscudoEnCincoSegundos());
            }
            return;
        }

        // 2. Si el escudo está roto o recargando, el daño pasa a los corazones rosados
        vidas--;
        ActualizarUI();
        if (vidas <= 0)
            Invoke(nameof(Reiniciar), 1.5f);
    }

    private void MostrarCorazonEscudoTransparente()
    {
        if (corazonEscudoCeleste == null) return;
        if (rutinaCorazonEscudo != null) StopCoroutine(rutinaCorazonEscudo);
        rutinaCorazonEscudo = StartCoroutine(RutinaCorazonEscudo());
    }

    private IEnumerator RutinaCorazonEscudo()
    {
        Color c = corazonEscudoCeleste.color;
        c.a = alphaEscudoAlGolpe;
        corazonEscudoCeleste.color = c;
        corazonEscudoCeleste.gameObject.SetActive(true);

        yield return new WaitForSeconds(duracionVisibleCorazonEscudo);

        corazonEscudoCeleste.gameObject.SetActive(false);
    }

    private void MostrarCapsula3D()
    {
        if (capsulaEscudo3D == null) return;
        if (rutinaCapsula3D != null) StopCoroutine(rutinaCapsula3D);
        rutinaCapsula3D = StartCoroutine(RutinaCapsula3D());
    }

    private IEnumerator RutinaCapsula3D()
    {
        capsulaEscudo3D.SetActive(true);
        yield return new WaitForSeconds(duracionCapsula3D);
        capsulaEscudo3D.SetActive(false);
    }

    private IEnumerator RecargarEscudoEnCincoSegundos()
    {
        escudoRecargando = true;
        yield return new WaitForSeconds(tiempoRecargaEscudo);
        cargasEscudo = cargasEscudoMaximas;
        escudoRecargando = false;
    }

    void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ActualizarUI()
    {
        if (textoPiezas != null)
            textoPiezas.text = "Piezas: " + piezas + "/" + piezasTotales;

        for (int i = 0; i < corazones.Count; i++)
            corazones[i].color = i < vidas ? Color.white : new Color(1, 1, 1, 0.2f);
    }
}