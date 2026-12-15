using System.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PortalPlacer : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager imageManager;
    [SerializeField] private string nombreImagen = "PosterPortal";
    [SerializeField] private GameObject portalPrefab;
    [SerializeField] private float separacion = 0.05f;
    [SerializeField] private Texture2D posterPortalTexture;
    [SerializeField] private Texture2D posterEstacionTexture;

    private GameObject portal;

    private void Start()
    {
        StartCoroutine(CrearBibliotecaRuntime());
    }

    private IEnumerator CrearBibliotecaRuntime()
    {
        yield return new WaitUntil(
            () => ARSession.state >= ARSessionState.Ready);

        if (imageManager == null ||
            posterPortalTexture == null ||
            posterEstacionTexture == null)
        {
            Debug.LogError(
                "Faltan referencias para crear la biblioteca AR runtime.");
            yield break;
        }

        var runtimeLibrary = imageManager.CreateRuntimeLibrary();
        imageManager.referenceLibrary = runtimeLibrary;

        var mutableLibrary =
            runtimeLibrary as MutableRuntimeReferenceImageLibrary;
        if (mutableLibrary == null)
        {
            Debug.LogError(
                "El proveedor AR no admite biblioteca de imágenes mutable.");
            yield break;
        }

        var portalJob = mutableLibrary.ScheduleAddImageWithValidationJob(
            posterPortalTexture,
            "PosterPortal",
            0.297f);
        portalJob.jobHandle.Complete();

        var estacionJob = mutableLibrary.ScheduleAddImageWithValidationJob(
            posterEstacionTexture,
            "PosterEstacion",
            0.297f);
        estacionJob.jobHandle.Complete();

        if (portalJob.status != AddReferenceImageJobStatus.Success ||
            estacionJob.status != AddReferenceImageJobStatus.Success)
        {
            Debug.LogError(
                "No se pudieron agregar los pósters a la biblioteca AR.");
        }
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
        if (portal != null) return;

        foreach (ARTrackedImage image in args.added) IntentarAbrir(image);
        foreach (ARTrackedImage image in args.updated) IntentarAbrir(image);
    }

    private void IntentarAbrir(ARTrackedImage image)
    {
        if (portal != null || portalPrefab == null) return;
        if (image.trackingState != TrackingState.Tracking) return;
        if (image.referenceImage.name != nombreImagen) return;

        Transform camara = Camera.main.transform;
        Vector3 haciaJugador = camara.position - image.transform.position;
        haciaJugador.y = 0f;

        if (haciaJugador.sqrMagnitude < 0.0001f)
            haciaJugador = Vector3.forward;

        haciaJugador.Normalize();
        Vector3 posicion = image.transform.position + haciaJugador * separacion;
        Quaternion rotacion = Quaternion.LookRotation(haciaJugador, Vector3.up);

        portal = Instantiate(portalPrefab, posicion, rotacion);
        EnemySpawner spawner = portal.GetComponentInChildren<EnemySpawner>();
        GameManager.Instance.IniciarPartida(spawner);
    }
}
