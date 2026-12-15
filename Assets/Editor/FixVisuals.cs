using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FixVisuals
{
    private const string ScenePath = "Assets/Scenes/EscenaJuego.unity";

    [MenuItem("Brecha AR/Corregir materiales Android")]
    public static void Corregir()
    {
        EditorSceneManager.OpenScene(ScenePath);

        var portal = CrearMaterial("PortalAndroid",
            new Color(0.05f, 0.75f, 0.45f));
        var enemigo = CrearMaterial("EnemigoAndroid",
            new Color(0.15f, 0.55f, 0.85f));
        var arma = CrearMaterial("ArmaAndroid",
            new Color(0.18f, 0.22f, 0.28f));
        var nucleo = CrearMaterial("NucleoAndroid",
            new Color(0.95f, 0.75f, 0.15f));

        foreach (var renderer in Object.FindObjectsOfType<MeshRenderer>())
        {
            string nombre = renderer.gameObject.name.ToLowerInvariant();
            Material material;

            if (nombre.Contains("nucleo"))
                material = nucleo;
            else if (nombre.Contains("arma") ||
                     nombre.Contains("modelo") &&
                     renderer.transform.IsChildOf(
                         GameObject.Find("Main Camera").transform))
                material = arma;
            else if (nombre.Contains("anillo") ||
                     nombre.Contains("portal"))
                material = portal;
            else
                material = enemigo;

            renderer.sharedMaterial = material;
        }

        EditorSceneManager.MarkSceneDirty(
            EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(
            EditorSceneManager.GetActiveScene(),
            ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Materiales Android corregidos.");
    }

    private static Material CrearMaterial(string nombre, Color color)
    {
        string path = "Assets/Materials/" + nombre + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            var shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Unlit/Texture");
            material = new Material(shader) { name = nombre };
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_Color", color);
        EditorUtility.SetDirty(material);
        return material;
    }
}
