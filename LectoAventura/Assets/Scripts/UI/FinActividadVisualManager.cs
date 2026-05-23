using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinActividadVisualManager : MonoBehaviour
{
    private const string RutaFondo = "Imagenes/Portada/fin_actividad_fondo";
    private const string RutaBotonResultados = "Imagenes/Portada/fin_actividad_boton_resultados";
    private const string NombreFondo = "ImagenFondoFinActividad";
    private static readonly Vector2 PosicionBotonResultados = new Vector2(22f, 112f);
    private static readonly Vector2 TamanoBotonResultados = new Vector2(500f, 138f);

    private void OnEnable()
    {
        if (Application.isPlaying)
        {
            AplicarEstilo();
        }
    }

    private void OnValidate()
    {
    }

    private void Start()
    {
        AplicarEstilo();
    }

    private void AplicarEstilo()
    {
        Canvas canvas = BuscarCanvasDeEscena();
        Camera camara = Camera.main;

        if (canvas == null || camara == null)
        {
            return;
        }

        Texture2D texturaFondo = Resources.Load<Texture2D>(RutaFondo);
        Texture2D texturaBotonResultados = Resources.Load<Texture2D>(RutaBotonResultados);

        if (texturaFondo == null)
        {
            Debug.LogWarning("Faltan assets visuales para la escena FinActividad.");
            return;
        }

        camara.backgroundColor = new Color(0.19f, 0.56f, 0.89f, 1f);

        CrearOActualizarFondo(canvas.transform, CrearSprite(texturaFondo));
        OcultarElemento(canvas.transform, "TituloMenu");
        OcultarBotonesSecundarios(canvas.transform);

        ConfigurarBotonResultados(
            canvas.transform.Find("BotonResultados"),
            texturaBotonResultados != null ? CrearSprite(texturaBotonResultados) : null,
            PosicionBotonResultados,
            TamanoBotonResultados);
    }

    private void CrearOActualizarFondo(Transform canvas, Sprite fondoSprite)
    {
        Transform fondoTransform = canvas.Find(NombreFondo);
        Image fondoImagen;
        RectTransform rect;

        if (fondoTransform == null)
        {
            GameObject fondo = new GameObject(NombreFondo, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fondo.transform.SetParent(canvas, false);
            fondo.transform.SetAsFirstSibling();
            fondoImagen = fondo.GetComponent<Image>();
            rect = fondo.GetComponent<RectTransform>();
        }
        else
        {
            fondoImagen = fondoTransform.GetComponent<Image>();
            rect = fondoTransform.GetComponent<RectTransform>();
            fondoTransform.SetAsFirstSibling();
        }

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);

        fondoImagen.sprite = fondoSprite;
        fondoImagen.type = Image.Type.Simple;
        fondoImagen.preserveAspect = false;
        fondoImagen.color = Color.white;
        fondoImagen.raycastTarget = false;
    }

    private void ConfigurarBotonResultados(Transform botonTransform, Sprite sprite, Vector2 posicion, Vector2 tamano)
    {
        if (botonTransform == null)
        {
            return;
        }

        botonTransform.gameObject.SetActive(true);
        botonTransform.SetAsLastSibling();

        RectTransform rect = botonTransform.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        Button boton = botonTransform.GetComponent<Button>();
        Image imagen = botonTransform.GetComponent<Image>();
        if (boton == null || imagen == null)
        {
            return;
        }

        if (sprite != null)
        {
            imagen.sprite = sprite;
            imagen.color = Color.white;
        }
        else
        {
            imagen.sprite = null;
            imagen.color = new Color(1f, 1f, 1f, 0.92f);
        }
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = false;
        imagen.enabled = true;
        imagen.raycastTarget = true;

        OcultarContenidoInterno(botonTransform);

        LectoAventuraButtonStyle.Aplicar(boton, imagen, null, sprite, new Color(0.08f, 0.28f, 0.58f, 1f));
    }

    private static void OcultarElemento(Transform padre, string nombre)
    {
        Transform elemento = padre.Find(nombre);
        if (elemento != null)
        {
            elemento.gameObject.SetActive(false);
        }
    }

    private static void OcultarBotonesSecundarios(Transform canvas)
    {
        OcultarElemento(canvas, "BotonVolver");
        OcultarElemento(canvas, "BotonSalir");
    }

    private static void OcultarContenidoInterno(Transform botonTransform)
    {
        foreach (Transform hijo in botonTransform)
        {
            hijo.gameObject.SetActive(false);
        }
    }

    private static Canvas BuscarCanvasDeEscena()
    {
        Scene escenaActual = SceneManager.GetActiveScene();
        GameObject[] raices = escenaActual.GetRootGameObjects();

        foreach (GameObject raiz in raices)
        {
            Canvas[] canvasEncontrados = raiz.GetComponentsInChildren<Canvas>(true);
            foreach (Canvas canvas in canvasEncontrados)
            {
                if (canvas != null && canvas.gameObject.scene == escenaActual && canvas.name != "FadeCanvas")
                {
                    return canvas;
                }
            }
        }

        return null;
    }

    private static Sprite CrearSprite(Texture2D textura)
    {
        return Sprite.Create(
            textura,
            new Rect(0f, 0f, textura.width, textura.height),
            new Vector2(0.5f, 0.5f),
            100f,
            0u,
            SpriteMeshType.FullRect,
            Vector4.zero,
            false);
    }
}
