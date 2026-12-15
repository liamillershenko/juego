// GameManager.cs · Proyecto «Brecha AR» · Unity 2022.3 + AR Foundation 5.x
// Estado de la partida, vida, puntaje e interfaz (HUD).

using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum GameState { Escaneando, Jugando, Victoria, Derrota }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Jugador")]
    [SerializeField] private int vidaMaxima = 5;

    [Header("Textos (TextMeshPro)")]
    [SerializeField] private TMP_Text textoVida;
    [SerializeField] private TMP_Text textoPuntaje;
    [SerializeField] private TMP_Text textoOleada;
    [SerializeField] private TMP_Text textoMunicion;
    [SerializeField] private TMP_Text textoMensaje;

    [Header("Barras (Image tipo Filled)")]
    [SerializeField] private Image barraRecarga;        // progreso en la estación
    [SerializeField] private GameObject panelNucleo;     // contenedor de la barra
    [SerializeField] private Image barraNucleo;         // vida del núcleo

    [Header("Paneles")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private GameObject panelDerrota;

    public GameState Estado { get; private set; } = GameState.Escaneando;
    public bool Jugando => Estado == GameState.Jugando;
    public int Puntaje => puntaje;

    // Otros scripts pueden reaccionar al daño (destello, vibración…).
    public event Action AlRecibirDanio;

    private int vida;
    private int puntaje;

    private void Awake() { Instance = this; }

    private void Start()
    {
        vida = vidaMaxima;
        if (hud != null) hud.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
        MostrarRecarga(0f);
        MostrarNucleo(0f);
        Mensaje("Apunta al póster del portal");
        ActualizarHUD();
    }

    // PortalPlacer → cuando aparece el portal.
    public void IniciarPartida(EnemySpawner spawner)
    {
        if (Estado != GameState.Escaneando) return;
        Estado = GameState.Jugando;
        if (hud != null) hud.SetActive(true);
        Mensaje("¡La brecha se abrió!");
        if (spawner != null) spawner.Comenzar();
        else Debug.LogWarning("El Prefab del portal no tiene EnemySpawner.");
    }

    public void MostrarOleada(int numero, int total)
    {
        if (textoOleada != null) textoOleada.text = "Oleada " + numero + "/" + total;
        Mensaje(numero == total ? "¡Oleada final!" : "Oleada " + numero);
    }

    public void MostrarMunicion(int actual, int maxima)
    {
        if (textoMunicion != null) textoMunicion.text = actual + " / " + maxima;
    }

    public void MostrarRecarga(float progreso)          // 0 = oculta
    {
        if (barraRecarga == null) return;
        barraRecarga.gameObject.SetActive(progreso > 0f);
        barraRecarga.fillAmount = Mathf.Clamp01(progreso);
    }

    public void MostrarNucleo(float vidaRelativa)       // 0 = oculta
    {
        if (panelNucleo != null) panelNucleo.SetActive(vidaRelativa > 0f);
        if (barraNucleo != null) barraNucleo.fillAmount = Mathf.Clamp01(vidaRelativa);
    }

    public void SumarPuntos(int puntos)
    {
        if (!Jugando) return;
        puntaje += puntos;
        ActualizarHUD();
    }

    public void RecibirDanio(int danio)
    {
        if (!Jugando) return;
        vida = Mathf.Max(0, vida - danio);
        ActualizarHUD();
        if (AlRecibirDanio != null) AlRecibirDanio();
        if (vida == 0) Terminar(false);
    }

    // PortalCore → cuando el núcleo es destruido.
    public void GanarPartida()
    {
        if (Jugando) Terminar(true);
    }

    private void Terminar(bool gano)
    {
        Estado = gano ? GameState.Victoria : GameState.Derrota;
        if (hud != null) hud.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(gano);
        if (panelDerrota != null) panelDerrota.SetActive(!gano);
        MostrarNucleo(0f);
        Mensaje(gano ? "¡Brecha cerrada!" : "La brecha te superó");
    }

    public void Reiniciar()                              // botón Reiniciar
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Mensaje(string texto)
    {
        if (textoMensaje != null) textoMensaje.text = texto;
    }

    private void ActualizarHUD()
    {
        if (textoVida != null) textoVida.text = "Vida: " + vida;
        if (textoPuntaje != null) textoPuntaje.text = "Puntaje: " + puntaje;
    }
}
