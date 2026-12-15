using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Oleada
{
    public int cantidad = 5;
    public float intervalo = 3f;
    public float multiplicadorVelocidad = 1f;
}

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy[] prefabsEnemigos;
    [SerializeField] private Transform puntoSalida;
    [SerializeField] private float pausaEntreOleadas = 3f;
    [SerializeField] private List<Oleada> oleadas = new List<Oleada>
    {
        new Oleada { cantidad = 5, intervalo = 3f, multiplicadorVelocidad = 1f },
        new Oleada { cantidad = 8, intervalo = 2.5f, multiplicadorVelocidad = 1.2f },
        new Oleada { cantidad = 12, intervalo = 2f, multiplicadorVelocidad = 1.4f }
    };

    [Header("Fase final")]
    [SerializeField] private PortalCore nucleo;
    [SerializeField] private float intervaloRefuerzos = 4f;

    private int vivos;
    private bool ejecutando;

    public void Comenzar()
    {
        if (ejecutando) return;
        ejecutando = true;
        StartCoroutine(EjecutarOleadas());
    }

    private IEnumerator EjecutarOleadas()
    {
        for (int i = 0; i < oleadas.Count; i++)
        {
            GameManager.Instance.MostrarOleada(i + 1, oleadas.Count);
            yield return new WaitForSeconds(pausaEntreOleadas);

            for (int n = 0; n < oleadas[i].cantidad; n++)
            {
                if (!GameManager.Instance.Jugando) yield break;
                Crear(oleadas[i].multiplicadorVelocidad);
                yield return new WaitForSeconds(oleadas[i].intervalo);
            }

            yield return new WaitUntil(
                () => vivos == 0 || !GameManager.Instance.Jugando);

            if (!GameManager.Instance.Jugando) yield break;
        }

        if (nucleo == null)
        {
            GameManager.Instance.GanarPartida();
            yield break;
        }

        nucleo.Activar();
        float multiplicadorFinal = oleadas.Count > 0
            ? oleadas[oleadas.Count - 1].multiplicadorVelocidad
            : 1f;

        while (nucleo.Activo && GameManager.Instance.Jugando)
        {
            yield return new WaitForSeconds(intervaloRefuerzos);
            if (nucleo.Activo && GameManager.Instance.Jugando)
                Crear(multiplicadorFinal);
        }
    }

    private void Crear(float multiplicador)
    {
        if (prefabsEnemigos == null || prefabsEnemigos.Length == 0) return;

        Transform salida = puntoSalida != null ? puntoSalida : transform;
        Enemy prefab = prefabsEnemigos[Random.Range(0, prefabsEnemigos.Length)];
        Enemy enemigo = Instantiate(prefab, salida.position, salida.rotation);
        RegistrarEnemigo(enemigo, multiplicador);
    }

    public void RegistrarEnemigo(Enemy enemigo, float multiplicador)
    {
        if (enemigo == null) return;
        enemigo.Configurar(this, multiplicador);
        vivos++;
    }

    public void EnemigoEliminado()
    {
        vivos = Mathf.Max(0, vivos - 1);
    }
}
