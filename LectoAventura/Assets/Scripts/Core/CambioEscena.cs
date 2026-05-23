using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CambioEscena : MonoBehaviour
{
    private const string UltimoModuloSceneKey = "UltimoModuloScene";

    private const string EscenaInicio = "Inicio";
    private const string EscenaMenuPrincipal = "MenuPrincipal";
    private const string EscenaInstrucciones = "Instrucciones";
    private const string EscenaModuloVisual = "ModuloVisualSeleccionar";
    private const string EscenaModuloEscuchar = "ModuloEscucharSeleccionar";
    private const string EscenaResultados = "Resultados";
    private const string EscenaModuloVisualFallback = "ModuloVisualSeleccionar";

    private void Start()
    {
        AsegurarBotonesDeEscena();
    }

    public void IrAInicio()
    {
        CargarEscena(EscenaInicio);
    }

    public void IrAMenuPrincipal()
    {
        CargarEscena(EscenaMenuPrincipal);
    }

    public void IrAInstrucciones()
    {
        CargarEscena(EscenaInstrucciones);
    }

    public void IrAModuloVisualSeleccionar()
    {
        CargarEscena(EscenaModuloVisual);
    }

    public void IrAModuloEscucharSeleccionar()
    {
        CargarEscena(EscenaModuloEscuchar);
    }

    public void IrAResultados()
    {
        CargarEscena(EscenaResultados);
    }

    public void ReintentarUltimoModulo()
    {
        string destino = PlayerPrefs.GetString(UltimoModuloSceneKey, EscenaModuloVisualFallback);
        CargarEscena(destino);
    }

    public void SalirDelJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void AsegurarBotonesDeEscena()
    {
        string escena = SceneManager.GetActiveScene().name;

        switch (escena)
        {
            case EscenaInicio:
                Vincular("BotonEmpezar", IrAMenuPrincipal);
                Vincular("BotonInstrucciones", IrAInstrucciones);
                Vincular("BotonSalir", SalirDelJuego);
                break;

            case EscenaMenuPrincipal:
                Vincular("BotonModuloVisual", IrAModuloVisualSeleccionar);
                Vincular("BotonModuloEscuchar", IrAModuloEscucharSeleccionar);
                Vincular("BotonVolver", IrAInicio);
                break;

            case EscenaInstrucciones:
                Vincular("BotonVolver", IrAInicio);
                break;

            case EscenaModuloVisual:
            case EscenaModuloEscuchar:
                Vincular("BotonVolverMenu", IrAMenuPrincipal);
                break;

            case "FinActividad":
                Vincular("BotonResultados", IrAResultados);
                Vincular("BotonVolver", IrAInicio);
                Vincular("BotonSalir", SalirDelJuego);
                break;

            case EscenaResultados:
                Vincular("BotonVolverMenu", IrAMenuPrincipal);
                Vincular("BotonReintentar", ReintentarUltimoModulo);
                break;
        }
    }

    private static void Vincular(string nombreBoton, UnityAction accion)
    {
        GameObject objeto = GameObject.Find(nombreBoton);
        Button boton = objeto != null ? objeto.GetComponent<Button>() : null;

        if (boton == null || TieneListenerValido(boton))
        {
            return;
        }

        boton.onClick.AddListener(accion);
    }

    private static bool TieneListenerValido(Button boton)
    {
        int total = boton.onClick.GetPersistentEventCount();
        for (int i = 0; i < total; i++)
        {
            if (boton.onClick.GetPersistentTarget(i) != null
                && !string.IsNullOrWhiteSpace(boton.onClick.GetPersistentMethodName(i)))
            {
                return true;
            }
        }

        return false;
    }

    private static void CargarEscena(string nombre)
    {
        SceneTransitionManager.LoadScene(nombre);
    }
}
