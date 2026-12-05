using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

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

    [Header("Victoria (opcional)")]
    public TextMeshProUGUI textoMensaje;   // un texto en el centro de la pantalla
    public float tiempoReinicio = 3f;

    int piezas;
    int vidas;
    bool ganado;
    List<Image> corazones = new List<Image>();

    public bool TodasRecogidas { get { return piezas >= piezasTotales; } }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        vidas = vidasMaximas;
        CrearCorazones();
        ActualizarUI();
        if (textoMensaje != null) textoMensaje.gameObject.SetActive(false);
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
            MostrarMensaje("¡Tienes todas las piezas! Vuelve a la nave");
    }

    public void PerderVida()
    {
        if (vidas <= 0 || ganado) return;
        vidas--;
        ActualizarUI();
        if (vidas <= 0)
            Invoke(nameof(Reiniciar), 1.5f);
    }

    // La llama la zona de la nave cuando llegas con todas las piezas
    public void Ganar()
    {
        if (ganado || !TodasRecogidas) return;
        ganado = true;
        MostrarMensaje("¡Nivel completado!");
        Invoke(nameof(Reiniciar), tiempoReinicio);
    }

    void MostrarMensaje(string texto)
    {
        if (textoMensaje == null) return;
        textoMensaje.text = texto;
        textoMensaje.gameObject.SetActive(true);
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