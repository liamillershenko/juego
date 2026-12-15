using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class RechargeStation : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager imageManager;
    [SerializeField] private string nombreImagen = "PosterEstacion";
    [SerializeField] private PlayerWeapon arma;
    [SerializeField] private float tiempoParaRecargar = 1f;
    [SerializeField] private float enfriamiento = 4f;
    [SerializeField] private GameObject hologramaPrefab;

    private ARTrackedImage estacion;
    private GameObject holograma;
    private Camera camara;
    private float tiempoEnfocando;
    private float disponibleEn;

    private void Start()
    {
        camara = Camera.main;
    }

    private void OnEnable()
    {
        if (imageManager != null)
            imageManager.trackedImagesChanged += OnCambios;
    }

    private void OnDisable()
    {
        if (imageManager != null)
            imageManager.trackedImagesChanged -= OnCambios;
    }

    private void OnCambios(ARTrackedImagesChangedEventArgs args)
    {
        foreach (ARTrackedImage image in args.added) Registrar(image);
        foreach (ARTrackedImage image in args.updated) Registrar(image);

        foreach (ARTrackedImage image in args.removed)
            if (image == estacion) estacion = null;
    }

    private void Registrar(ARTrackedImage image)
    {
        if (image.referenceImage.name != nombreImagen) return;

        estacion = image;
        if (holograma == null && hologramaPrefab != null)
            holograma = Instantiate(hologramaPrefab, image.transform, false);
    }

    private void Update()
    {
        bool enfocada = GameManager.Instance.Jugando
            && estacion != null
            && estacion.trackingState == TrackingState.Tracking
            && EnElCentro(estacion.transform.position);

        if (holograma != null) holograma.SetActive(enfocada);

        if (!enfocada || Time.time < disponibleEn
            || arma == null || arma.CargadorLleno)
        {
            tiempoEnfocando = 0f;
            GameManager.Instance.MostrarRecarga(0f);
            return;
        }

        tiempoEnfocando += Time.deltaTime;
        GameManager.Instance.MostrarRecarga(
            tiempoEnfocando / tiempoParaRecargar);

        if (tiempoEnfocando >= tiempoParaRecargar)
        {
            arma.RecargarCompleto();
            GameManager.Instance.Mensaje("¡Munición recargada!");
            disponibleEn = Time.time + enfriamiento;
            tiempoEnfocando = 0f;
        }
    }

    private bool EnElCentro(Vector3 puntoMundo)
    {
        if (camara == null) return false;

        Vector3 viewport = camara.WorldToViewportPoint(puntoMundo);
        return viewport.z > 0f
            && viewport.x > 0.25f && viewport.x < 0.75f
            && viewport.y > 0.25f && viewport.y < 0.75f;
    }
}
