using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.ARSubsystems;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.ARCore;
using UnityEngine.XR.Management;
using Unity.XR.CoreUtils;
using UnityEditor.XR.Management;
using UnityEditor.Build.Reporting;

public static class CrearEscenaBrechaAR
{
    private const string ScenePath = "Assets/Scenes/EscenaJuego.unity";
    private const string LibraryPath = "Assets/ReferenceImageLibrary.asset";

    [MenuItem("Brecha AR/Crear escena y prefabs")]
    public static void Crear()
    {
        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Materials");
        CrearCapaEnemigos();

        var scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single);

        var ar = CrearAR();
        var enemyOne = CrearEnemigo("Explorador", 2, 0.35f, 10, false);
        var enemyTwo = CrearEnemigo("DronPlatillo", 1, 0.6f, 15, true);
        var portalPrefab = CrearPortal(new[] { enemyOne, enemyTwo });
        CrearGameSystems(ar.Manager, ar.Camera, portalPrefab);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        Debug.Log("EscenaJuego creada con jerarquía, prefabs y referencias.");
    }

    [MenuItem("Brecha AR/Validar escena")]
    public static void Validar()
    {
        EditorSceneManager.OpenScene(ScenePath);
        var errores = new List<string>();

        Check(
            UnityEngine.Object.FindObjectOfType<ARSession>() != null,
            "Falta AR Session.",
            errores);
        var origin = UnityEngine.Object.FindObjectOfType<XROrigin>();
        Check(origin != null, "Falta XR Origin.", errores);
        Check(
            origin != null && origin.Camera != null,
            "XR Origin no tiene Main Camera.",
            errores);
        Check(
            origin != null && origin.CameraFloorOffsetObject != null,
            "XR Origin no tiene Camera Offset.",
            errores);

        var manager =
            UnityEngine.Object.FindObjectOfType<ARTrackedImageManager>();
        Check(manager != null, "Falta ARTrackedImageManager.", errores);
        Check(
            manager != null && manager.referenceLibrary != null,
            "Falta ReferenceImageLibrary.",
            errores);
        Check(
            manager != null && manager.referenceLibrary.count == 2,
            "La biblioteca debe tener 2 pósters.",
            errores);
        Check(
            manager != null && manager.trackedImagePrefab == null,
            "Tracked Image Prefab debe estar vacío.",
            errores);

        if (manager != null && manager.referenceLibrary != null)
        {
            var names = new HashSet<string>();
            for (int i = 0; i < manager.referenceLibrary.count; i++)
                names.Add(manager.referenceLibrary[i].name);
            Check(names.Contains("PosterPortal"), "Falta PosterPortal.", errores);
            Check(names.Contains("PosterEstacion"),
                "Falta PosterEstacion.", errores);
        }

        var systems = GameObject.Find("GameSystems");
        Check(systems != null, "Falta GameSystems.", errores);
        if (systems != null)
        {
            Check(systems.GetComponent<GameManager>() != null,
                "Falta GameManager.", errores);
            Check(systems.GetComponent<PortalPlacer>() != null,
                "Falta PortalPlacer.", errores);
            Check(systems.GetComponent<RechargeStation>() != null,
                "Falta RechargeStation.", errores);
            Check(systems.GetComponent<PlayerWeapon>() != null,
                "Falta PlayerWeapon.", errores);
            Check(systems.GetComponent<DamageFlash>() != null,
                "Falta DamageFlash.", errores);
            Check(systems.GetComponent<AudioSource>() != null,
                "Falta AudioSource.", errores);
        }

        Check(GameObject.Find("Canvas") != null, "Falta Canvas.", errores);
        Check(GameObject.Find("Canvas/HUD/Vida") != null,
            "Falta texto Vida.", errores);
        Check(GameObject.Find("Canvas/HUD/Municion") != null,
            "Falta texto Municion.", errores);
        Check(GameObject.Find("Canvas/HUD/Puntaje") != null,
            "Falta texto Puntaje.", errores);
        Check(GameObject.Find("Canvas/HUD/Oleada") != null,
            "Falta texto Oleada.", errores);
        Check(GameObject.Find("Canvas/Mira") != null,
            "Falta Mira.", errores);
        Check(GameObject.Find("Canvas/HUD/BotonDisparar") != null,
            "Falta BotonDisparar.", errores);
        Check(GameObject.Find("Canvas/HUD/BarraRecarga") != null,
            "Falta BarraRecarga.", errores);
        Check(GameObject.Find("Canvas/PanelNucleo/BarraNucleo") != null,
            "Falta barra del núcleo.", errores);
        Check(GameObject.Find("Canvas/Destello") != null,
            "Falta Destello.", errores);
        Check(GameObject.Find("Canvas/TextoMensaje") != null,
            "Falta TextoMensaje.", errores);
        Check(GameObject.Find("Canvas/PanelVictoria/Reiniciar") != null,
            "Falta Reiniciar victoria.", errores);
        Check(GameObject.Find("Canvas/PanelDerrota/Reiniciar") != null,
            "Falta Reiniciar derrota.", errores);

        var portal = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Portal.prefab");
        Check(portal != null, "Falta Prefab Portal.", errores);
        if (portal != null)
        {
            var spawner = portal.GetComponentInChildren<EnemySpawner>();
            Check(spawner != null, "Portal no tiene EnemySpawner.", errores);
            Check(portal.transform.Find("PuntoSalida") != null,
                "Portal no tiene PuntoSalida.", errores);
            var nucleo = portal.transform.Find("Nucleo");
            Check(nucleo != null, "Portal no tiene Nucleo.", errores);
            Check(nucleo != null && nucleo.GetComponent<PortalCore>() != null,
                "Nucleo no tiene PortalCore.", errores);
            Check(nucleo != null && nucleo.GetComponent<Collider>() != null,
                "Nucleo no tiene Collider.", errores);
        }

        Check(AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Explorador.prefab") != null,
            "Falta Prefab Explorador.", errores);
        Check(AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/DronPlatillo.prefab") != null,
            "Falta Prefab DronPlatillo.", errores);

        if (errores.Count == 0)
            Debug.Log("Validación Brecha AR: todo correcto.");
        else
            Debug.LogError(
                "Validación Brecha AR:\n- " +
                string.Join("\n- ", errores));
    }

    [MenuItem("Brecha AR/Construir APK")]
    public static void ConstruirAPK()
    {
        ConfigurarAndroid();
        ConfigurarARCore();

        EditorSceneManager.OpenScene(ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        if (!Directory.Exists("Builds"))
            Directory.CreateDirectory("Builds");

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Builds/BrechaAR.apk",
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception(
                "La compilación Android falló: " +
                report.summary.result);

        Debug.Log("APK creado: " +
            Path.GetFullPath(options.locationPathName));
    }

    private static void ConfigurarAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(
            BuildTargetGroup.Android,
            BuildTarget.Android);
        EditorUserBuildSettings.androidBuildSystem =
            AndroidBuildSystem.Gradle;

        PlayerSettings.productName = "Brecha AR";
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android,
            "com.inacap.brechaar");
        PlayerSettings.SetScriptingBackend(
            BuildTargetGroup.Android,
            ScriptingImplementation.IL2CPP);
        PlayerSettings.SetIl2CppCompilerConfiguration(
            BuildTargetGroup.Android,
            Il2CppCompilerConfiguration.Release);

        PlayerSettings.Android.targetArchitectures =
            AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion =
            AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.Android.targetSdkVersion =
            AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.SetUseDefaultGraphicsAPIs(
            BuildTarget.Android,
            false);
        PlayerSettings.SetGraphicsAPIs(
            BuildTarget.Android,
            new[] { GraphicsDeviceType.OpenGLES3 });
    }

    private static void ConfigurarARCore()
    {
        EnsureFolder("Assets", "XR");

        const string path =
            "Assets/XR/XRGeneralSettingsPerBuildTarget.asset";
        if (AssetDatabase.LoadAssetAtPath<
                XRGeneralSettingsPerBuildTarget>(path) != null)
            AssetDatabase.DeleteAsset(path);

        var settings = ScriptableObject.CreateInstance<
            XRGeneralSettingsPerBuildTarget>();
        settings.name = "XRGeneralSettingsPerBuildTarget";
        AssetDatabase.CreateAsset(settings, path);

        settings.CreateDefaultSettingsForBuildTarget(
            BuildTargetGroup.Android);
        settings.CreateDefaultManagerSettingsForBuildTarget(
            BuildTargetGroup.Android);

        var general = settings.SettingsForBuildTarget(
            BuildTargetGroup.Android);
        general.InitManagerOnStart = true;

        var loader = AssetDatabase.LoadAssetAtPath<ARCoreLoader>(
            "Assets/XR/Loaders/ARCoreLoader.asset");
        if (loader == null)
            throw new Exception("No se encontró ARCoreLoader.asset.");

        general.Manager.loaders = new List<XRLoader> { loader };
        EditorUtility.SetDirty(general.Manager);
        EditorUtility.SetDirty(general);
        EditorUtility.SetDirty(settings);

        EditorBuildSettings.AddConfigObject(
            XRGeneralSettings.k_SettingsKey,
            settings,
            true);
        AssetDatabase.SaveAssets();
    }

    private static void Check(
        bool condition,
        string mensaje,
        List<string> errores)
    {
        if (!condition) errores.Add(mensaje);
    }

    private static (ARTrackedImageManager Manager, Camera Camera) CrearAR()
    {
        var session = new GameObject("AR Session");
        session.AddComponent<ARSession>();

        var originObject = new GameObject("XR Origin");
        var origin = originObject.AddComponent<XROrigin>();

        var offset = new GameObject("Camera Offset");
        offset.transform.SetParent(originObject.transform, false);

        var cameraObject = new GameObject(
            "Main Camera",
            typeof(Camera),
            typeof(AudioListener),
            typeof(ARCameraManager),
            typeof(ARCameraBackground));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(offset.transform, false);

        var camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.nearClipPlane = 0.05f;

        origin.Camera = camera;
        origin.CameraFloorOffsetObject = offset;

        var manager = originObject.AddComponent<ARTrackedImageManager>();
        manager.referenceLibrary = CrearBiblioteca();
        manager.trackedImagePrefab = null;

        var arma = new GameObject("Arma");
        arma.transform.SetParent(camera.transform, false);
        arma.transform.localPosition = new Vector3(0.12f, -0.12f, 0.3f);

        var armaVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        armaVisual.name = "Modelo";
        armaVisual.transform.SetParent(arma.transform, false);
        armaVisual.transform.localScale = new Vector3(0.12f, 0.12f, 0.35f);
        QuitarCollider(armaVisual);

        var fogonazo = new GameObject("Fogonazo");
        fogonazo.transform.SetParent(camera.transform, false);
        fogonazo.transform.localPosition = new Vector3(0.12f, -0.12f, 0.55f);
        fogonazo.AddComponent<ParticleSystem>();

        return (manager, camera);
    }

    private static XRReferenceImageLibrary CrearBiblioteca()
    {
        if (AssetDatabase.LoadAssetAtPath<XRReferenceImageLibrary>(
                LibraryPath) != null)
            AssetDatabase.DeleteAsset(LibraryPath);

        var library = ScriptableObject.CreateInstance<XRReferenceImageLibrary>();
        AgregarImagen(library, "PosterPortal",
            "Assets/Posters/poster_portal_imprimir_A4.png");
        AgregarImagen(library, "PosterEstacion",
            "Assets/Posters/poster_estacion_imprimir_A4.png");

        AssetDatabase.CreateAsset(library, LibraryPath);
        AssetDatabase.SaveAssets();
        return library;
    }

    private static void AgregarImagen(
        XRReferenceImageLibrary library,
        string nombre,
        string ruta)
    {
        var importer = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.isReadable = true;
            AssetDatabase.WriteImportSettingsIfDirty(ruta);
        }

        AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate);
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        if (texture == null)
        {
            Debug.LogError("No se pudo cargar el póster: " + ruta);
            return;
        }

        library.Add();
        int index = library.count - 1;
        library.SetName(index, nombre);
        library.SetTexture(index, texture, true);
        library.SetSpecifySize(index, true);
        library.SetSize(index, new Vector2(0.297f, 0.21f));
    }

    private static Enemy CrearEnemigo(
        string nombre,
        int vida,
        float velocidad,
        int puntos,
        bool dron)
    {
        var root = new GameObject(nombre);
        root.layer = LayerMask.NameToLayer("Enemigos");
        var enemy = root.AddComponent<Enemy>();

        var collider = root.AddComponent<CapsuleCollider>();
        collider.height = 0.55f;
        collider.radius = 0.16f;
        collider.center = Vector3.up * 0.25f;

        if (dron)
            CrearDron(root.transform);
        else
            CrearExplorador(root.transform);

        SetField(enemy, "vida", vida);
        SetField(enemy, "velocidad", velocidad);
        SetField(enemy, "distanciaAtaque", 0.6f);
        SetField(enemy, "danio", 1);
        SetField(enemy, "intervaloAtaque", 1.5f);
        SetField(enemy, "puntos", puntos);

        string path = "Assets/Prefabs/" + nombre + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(path)
            .GetComponent<Enemy>();
    }

    private static void CrearExplorador(Transform parent)
    {
        var body = CrearPrimitiva(PrimitiveType.Capsule, "Modelo", parent);
        QuitarCollider(body);
        body.transform.localPosition = Vector3.up * 0.25f;
        body.transform.localScale = new Vector3(0.18f, 0.22f, 0.18f);

        var head = CrearPrimitiva(PrimitiveType.Sphere, "Cabeza", parent);
        QuitarCollider(head);
        head.transform.localPosition = Vector3.up * 0.48f;
        head.transform.localScale = new Vector3(0.24f, 0.19f, 0.22f);

        var eye = CrearPrimitiva(PrimitiveType.Sphere, "Ojo", parent);
        QuitarCollider(eye);
        eye.transform.localPosition = new Vector3(0f, 0.49f, -0.19f);
        eye.transform.localScale = new Vector3(0.07f, 0.08f, 0.025f);
    }

    private static void CrearDron(Transform parent)
    {
        var baseDron = CrearPrimitiva(PrimitiveType.Cylinder, "Modelo", parent);
        QuitarCollider(baseDron);
        baseDron.transform.localPosition = Vector3.up * 0.25f;
        baseDron.transform.localScale = new Vector3(0.25f, 0.07f, 0.25f);

        var dome = CrearPrimitiva(PrimitiveType.Sphere, "Cabina", parent);
        QuitarCollider(dome);
        dome.transform.localPosition = Vector3.up * 0.42f;
        dome.transform.localScale = new Vector3(0.22f, 0.14f, 0.22f);
    }

    private static GameObject CrearPortal(Enemy[] enemigos)
    {
        var root = new GameObject("Portal");
        var spawner = root.AddComponent<EnemySpawner>();

        var ringOne = CrearPrimitiva(PrimitiveType.Cylinder, "AnilloExterior", root.transform);
        QuitarCollider(ringOne);
        ringOne.transform.localScale = new Vector3(0.9f, 0.025f, 0.9f);
        ringOne.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        var ringTwo = CrearPrimitiva(PrimitiveType.Cylinder, "AnilloMedio", root.transform);
        QuitarCollider(ringTwo);
        ringTwo.transform.localScale = new Vector3(0.65f, 0.035f, 0.65f);
        ringTwo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        var ringThree = CrearPrimitiva(PrimitiveType.Cylinder, "AnilloInterior", root.transform);
        QuitarCollider(ringThree);
        ringThree.transform.localScale = new Vector3(0.4f, 0.045f, 0.4f);
        ringThree.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        var salida = new GameObject("PuntoSalida");
        salida.transform.SetParent(root.transform, false);
        salida.transform.localPosition = new Vector3(0f, 0f, 0.1f);

        var nucleoObject = new GameObject("Nucleo");
        nucleoObject.transform.SetParent(root.transform, false);
        nucleoObject.transform.localPosition = new Vector3(0f, 0f, 0.25f);
        nucleoObject.layer = LayerMask.NameToLayer("Enemigos");

        var nucleoCollider = nucleoObject.AddComponent<SphereCollider>();
        nucleoCollider.radius = 0.18f;
        var core = nucleoObject.AddComponent<PortalCore>();

        var nucleoVisual = CrearPrimitiva(
            PrimitiveType.Sphere, "ModeloNucleo", nucleoObject.transform);
        QuitarCollider(nucleoVisual);
        nucleoVisual.transform.localScale = Vector3.one * 0.18f;

        SetField(core, "vidaMaxima", 30);
        SetField(core, "modeloNucleo", nucleoVisual);
        SetField(core, "colisionador", nucleoCollider);

        SetField(spawner, "prefabsEnemigos", enemigos);
        SetField(spawner, "puntoSalida", salida.transform);
        SetField(spawner, "pausaEntreOleadas", 3f);
        SetField(spawner, "nucleo", core);
        SetField(spawner, "intervaloRefuerzos", 4f);
        SetField(spawner, "oleadas", new List<Oleada>
        {
            new Oleada { cantidad = 5, intervalo = 3f, multiplicadorVelocidad = 1f },
            new Oleada { cantidad = 8, intervalo = 2.5f, multiplicadorVelocidad = 1.2f },
            new Oleada { cantidad = 12, intervalo = 2f, multiplicadorVelocidad = 1.4f }
        });

        string path = "Assets/Prefabs/Portal.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    private static void CrearGameSystems(
        ARTrackedImageManager manager,
        Camera camera,
        GameObject portalPrefab)
    {
        var systems = new GameObject("GameSystems");
        var gameManager = systems.AddComponent<GameManager>();
        var portalPlacer = systems.AddComponent<PortalPlacer>();
        var rechargeStation = systems.AddComponent<RechargeStation>();
        var weapon = systems.AddComponent<PlayerWeapon>();
        var damageFlash = systems.AddComponent<DamageFlash>();
        var audioSource = systems.AddComponent<AudioSource>();

        var ui = CrearUI(gameManager, weapon);
        var arma = camera.transform.Find("Arma");
        var fogonazo = camera.transform.Find("Fogonazo").GetComponent<ParticleSystem>();

        SetField(gameManager, "vidaMaxima", 5);
        SetField(gameManager, "textoVida", ui.Vida);
        SetField(gameManager, "textoPuntaje", ui.Puntaje);
        SetField(gameManager, "textoOleada", ui.Oleada);
        SetField(gameManager, "textoMunicion", ui.Municion);
        SetField(gameManager, "textoMensaje", ui.Mensaje);
        SetField(gameManager, "barraRecarga", ui.BarraRecarga);
        SetField(gameManager, "panelNucleo", ui.PanelNucleo);
        SetField(gameManager, "barraNucleo", ui.BarraNucleo);
        SetField(gameManager, "hud", ui.Hud);
        SetField(gameManager, "panelVictoria", ui.PanelVictoria);
        SetField(gameManager, "panelDerrota", ui.PanelDerrota);

        SetField(portalPlacer, "imageManager", manager);
        SetField(portalPlacer, "nombreImagen", "PosterPortal");
        SetField(portalPlacer, "portalPrefab", portalPrefab);
        SetField(portalPlacer, "separacion", 0.05f);
        SetField(portalPlacer, "posterPortalTexture",
            AssetDatabase.LoadAssetAtPath<Texture2D>(
                "Assets/Posters/poster_portal_imprimir_A4.png"));
        SetField(portalPlacer, "posterEstacionTexture",
            AssetDatabase.LoadAssetAtPath<Texture2D>(
                "Assets/Posters/poster_estacion_imprimir_A4.png"));

        SetField(rechargeStation, "imageManager", manager);
        SetField(rechargeStation, "nombreImagen", "PosterEstacion");
        SetField(rechargeStation, "arma", weapon);
        SetField(rechargeStation, "tiempoParaRecargar", 1f);
        SetField(rechargeStation, "enfriamiento", 4f);

        SetField(weapon, "camara", camera);
        SetField(weapon, "danio", 1);
        SetField(weapon, "alcance", 15f);
        SetField(weapon, "cadencia", 0.25f);
        SetField(weapon, "municionMaxima", 12);
        SetField(weapon, "capasObjetivo",
            (LayerMask)(1 << LayerMask.NameToLayer("Enemigos")));
        SetField(weapon, "modeloArma", arma);
        SetField(weapon, "retroceso", 0.02f);
        SetField(weapon, "fogonazo", fogonazo);
        SetField(weapon, "audioSource", audioSource);

        SetField(damageFlash, "destello", ui.Destello);
        SetField(damageFlash, "alfaMaximo", 0.45f);
        SetField(damageFlash, "duracion", 0.35f);
    }

    private static UIRefs CrearUI(
        GameManager gameManager,
        PlayerWeapon weapon)
    {
        var canvasObject = new GameObject(
            "Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);

        var eventSystem = new GameObject(
            "EventSystem",
            typeof(EventSystem),
            typeof(StandaloneInputModule));

        var hud = CrearRect(canvasObject, "HUD");
        Stretch(hud);

        var vida = CrearTexto(hud.gameObject, "Vida", "Vida: 5",
            new Vector2(0f, 0.92f), new Vector2(0.24f, 1f), 48f);
        var puntaje = CrearTexto(hud.gameObject, "Puntaje", "Puntaje: 0",
            new Vector2(0.28f, 0.92f), new Vector2(0.72f, 1f), 48f);
        var oleada = CrearTexto(hud.gameObject, "Oleada", "Oleada",
            new Vector2(0.76f, 0.92f), new Vector2(1f, 1f), 48f);
        var municion = CrearTexto(hud.gameObject, "Municion", "12 / 12",
            new Vector2(0.76f, 0f), new Vector2(1f, 0.12f), 52f);

        var mira = CrearTexto(canvasObject, "Mira", "+",
            new Vector2(0.45f, 0.45f), new Vector2(0.55f, 0.55f), 72f);

        var mensaje = CrearTexto(canvasObject, "TextoMensaje",
            "Apunta al póster del portal",
            new Vector2(0.1f, 0.12f), new Vector2(0.9f, 0.2f), 42f);

        var barraRecarga = CrearImagen(hud.gameObject, "BarraRecarga",
            new Color(0.2f, 1f, 0.3f), true);
        SetRect(barraRecarga.rectTransform,
            new Vector2(0.25f, 0.22f), new Vector2(0.75f, 0.27f));

        var panelNucleo = CrearPanel(canvasObject, "PanelNucleo",
            new Color(0f, 0f, 0f, 0.65f));
        SetRect(panelNucleo.GetComponent<RectTransform>(),
            new Vector2(0.25f, 0.82f), new Vector2(0.75f, 0.9f));
        var barraNucleo = CrearImagen(panelNucleo, "BarraNucleo",
            new Color(0.2f, 0.8f, 1f), true);
        Stretch(barraNucleo.rectTransform);

        var destello = CrearImagen(canvasObject, "Destello",
            new Color(1f, 0f, 0f, 0f), false);
        Stretch(destello.rectTransform);
        destello.raycastTarget = false;

        CrearBoton(hud.gameObject, "BotonDisparar", "DISPARAR",
            weapon.Disparar,
            new Vector2(0.65f, 0.08f), new Vector2(0.95f, 0.2f));

        var panelVictoria = CrearPanel(canvasObject, "PanelVictoria",
            new Color(0f, 0.15f, 0.08f, 0.95f));
        Stretch(panelVictoria.GetComponent<RectTransform>());
        CrearTexto(panelVictoria, "Titulo", "¡BRECHA CERRADA!",
            new Vector2(0.1f, 0.65f), new Vector2(0.9f, 0.82f), 72f);
        CrearBoton(panelVictoria, "Reiniciar", "REINICIAR",
            gameManager.Reiniciar,
            new Vector2(0.3f, 0.25f), new Vector2(0.7f, 0.38f));

        var panelDerrota = CrearPanel(canvasObject, "PanelDerrota",
            new Color(0.18f, 0f, 0f, 0.95f));
        Stretch(panelDerrota.GetComponent<RectTransform>());
        CrearTexto(panelDerrota, "Titulo", "LA BRECHA TE SUPERÓ",
            new Vector2(0.1f, 0.65f), new Vector2(0.9f, 0.82f), 72f);
        CrearBoton(panelDerrota, "Reiniciar", "REINICIAR",
            gameManager.Reiniciar,
            new Vector2(0.3f, 0.25f), new Vector2(0.7f, 0.38f));

        return new UIRefs
        {
            Vida = vida,
            Puntaje = puntaje,
            Oleada = oleada,
            Municion = municion,
            Mensaje = mensaje,
            BarraRecarga = barraRecarga,
            PanelNucleo = panelNucleo,
            BarraNucleo = barraNucleo,
            Hud = hud.gameObject,
            Destello = destello,
            PanelVictoria = panelVictoria,
            PanelDerrota = panelDerrota
        };
    }

    private static RectTransform CrearRect(GameObject parent, string nombre)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(parent.transform, false);
        return go.GetComponent<RectTransform>();
    }

    private static Text CrearTexto(
        GameObject parent,
        string nombre,
        string texto,
        Vector2 anchorMin,
        Vector2 anchorMax,
        float fontSize)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent.transform, false);
        var rect = go.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax);
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = texto;
        text.fontSize = Mathf.RoundToInt(fontSize);
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static Image CrearImagen(
        GameObject parent,
        string nombre,
        Color color,
        bool filled)
    {
        var go = new GameObject(
            nombre,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        go.transform.SetParent(parent.transform, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        if (filled)
        {
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillOrigin = (int)Image.OriginHorizontal.Left;
            image.fillAmount = 0f;
        }
        return image;
    }

    private static GameObject CrearPanel(
        GameObject parent,
        string nombre,
        Color color)
    {
        return CrearImagen(parent, nombre, color, false).gameObject;
    }

    private static Button CrearBoton(
        GameObject parent,
        string nombre,
        string label,
        Action action,
        Vector2 anchorMin,
        Vector2 anchorMax)
    {
        var go = new GameObject(
            nombre,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));
        go.transform.SetParent(parent.transform, false);
        var rect = go.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax);
        var image = go.GetComponent<Image>();
        image.color = new Color(0f, 0.55f, 0.65f);
        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => action());
        CrearTexto(go, "Texto", label,
            Vector2.zero, Vector2.one, 42f);
        return button;
    }

    private static void SetRect(
        RectTransform rect,
        Vector2 anchorMin,
        Vector2 anchorMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Stretch(RectTransform rect)
    {
        SetRect(rect, Vector2.zero, Vector2.one);
    }

    private static GameObject CrearPrimitiva(
        PrimitiveType tipo,
        string nombre,
        Transform parent)
    {
        var go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void QuitarCollider(GameObject go)
    {
        var collider = go.GetComponent<Collider>();
        if (collider != null)
            UnityEngine.Object.DestroyImmediate(collider);
    }

    private static void CrearCapaEnemigos()
    {
        var tagManager = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(
            "ProjectSettings/TagManager.asset");
        if (tagManager == null) return;

        var serialized = new SerializedObject(tagManager);
        var layers = serialized.FindProperty("layers");
        if (layers == null) return;

        for (int i = 8; i < layers.arraySize; i++)
        {
            var layer = layers.GetArrayElementAtIndex(i);
            if (layer.stringValue == "Enemigos") return;
        }

        for (int i = 8; i < layers.arraySize; i++)
        {
            var layer = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(layer.stringValue))
            {
                layer.stringValue = "Enemigos";
                serialized.ApplyModifiedProperties();
                return;
            }
        }
    }

    private static void EnsureFolder(string parent, string nombre)
    {
        string path = parent + "/" + nombre;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, nombre);
    }

    private static void SetField(
        Component component,
        string name,
        object value)
    {
        var field = FindField(component.GetType(), name);
        if (field == null)
        {
            Debug.LogError("Campo no encontrado: " +
                component.GetType().Name + "." + name);
            return;
        }
        field.SetValue(component, value);
    }

    private static FieldInfo FindField(Type type, string name)
    {
        for (var current = type; current != null; current = current.BaseType)
        {
            var field = current.GetField(
                name,
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly);
            if (field != null) return field;
        }
        return null;
    }

    private sealed class UIRefs
    {
        public Text Vida;
        public Text Puntaje;
        public Text Oleada;
        public Text Municion;
        public Text Mensaje;
        public Image BarraRecarga;
        public GameObject PanelNucleo;
        public Image BarraNucleo;
        public GameObject Hud;
        public Image Destello;
        public GameObject PanelVictoria;
        public GameObject PanelDerrota;
    }
}
