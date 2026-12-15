using UnityEngine;
using UnityEngine.UI;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private Image destello;
    [SerializeField] private float alfaMaximo = 0.45f;
    [SerializeField] private float duracion = 0.35f;

    private float restante;

    private void Start()
    {
        GameManager.Instance.AlRecibirDanio += Destellar;
        FijarAlfa(0f);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AlRecibirDanio -= Destellar;
    }

    private void Destellar()
    {
        restante = duracion;
    }

    private void Update()
    {
        if (restante <= 0f) return;

        restante -= Time.deltaTime;
        FijarAlfa(
            alfaMaximo * Mathf.Clamp01(restante / duracion));
    }

    private void FijarAlfa(float alfa)
    {
        if (destello == null) return;

        Color color = destello.color;
        color.a = alfa;
        destello.color = color;
    }
}
