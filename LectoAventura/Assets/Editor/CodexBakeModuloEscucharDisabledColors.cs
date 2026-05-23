using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CodexBakeModuloEscucharDisabledColors
{
    public static void Bake()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/ModuloEscucharSeleccionar.unity");

        ModuloEscucharSeleccionarManager manager = Object.FindAnyObjectByType<ModuloEscucharSeleccionarManager>();
        if (manager == null)
            throw new System.InvalidOperationException("No se encontro ModuloEscucharSeleccionarManager.");

        MethodInfo method = typeof(ModuloEscucharSeleccionarManager).GetMethod(
            "ConstruirInterfaz",
            BindingFlags.Instance | BindingFlags.NonPublic);

        if (method == null)
            throw new System.InvalidOperationException("No se encontro ConstruirInterfaz.");

        method.Invoke(manager, null);

        foreach (InicioMenuButtonFeedback feedback in Object.FindObjectsByType<InicioMenuButtonFeedback>(FindObjectsInactive.Include))
            Object.DestroyImmediate(feedback);

        foreach (AudioSource audioSource in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include))
        {
            if (audioSource.gameObject.GetComponent<UnityEngine.UI.Button>() != null)
                Object.DestroyImmediate(audioSource);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }
}
