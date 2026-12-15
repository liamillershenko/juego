using System.IO;
using UnityEditor.Android;

public class RemoverUnityAndroidPermissions :
    IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string buildGradle = Path.Combine(path, "build.gradle");
        if (!File.Exists(buildGradle)) return;

        string contenido = File.ReadAllText(buildGradle);
        contenido = contenido.Replace(
            "    implementation(name: 'unityandroidpermissions', ext:'aar')",
            "");
        File.WriteAllText(buildGradle, contenido);
    }
}
