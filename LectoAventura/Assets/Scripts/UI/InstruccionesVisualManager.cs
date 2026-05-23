using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InstruccionesVisualManager : MonoBehaviour
{
    private const string RutaFondo = "Imagenes/Portada/instrucciones_usuario";
    private const string RutaBotonVolver = "Imagenes/Portada/menu_boton_base";
    private const string NombreFondo = "ImagenFondoInstrucciones";
    private const string NombreEtiquetaVolver = "EtiquetaVolver";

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
        Sprite spriteBotonVolver = CargarSprite(RutaBotonVolver);

        if (texturaFondo == null)
        {
            Debug.LogWarning("Falta el fondo visual para la escena Instrucciones.");
            return;
        }

        camara.backgroundColor = new Color(0.17f, 0.58f, 0.94f, 1f);

        CrearOActualizarFondo(canvas.transform, CrearSprite(texturaFondo));
        ConfigurarBotonVolver(AsegurarBotonVolver(canvas.transform), spriteBotonVolver);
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

    private static Transform AsegurarBotonVolver(Transform canvas)
    {
        Transform botonExistente = canvas.Find("BotonVolver");
        if (botonExistente != null)
        {
            return botonExistente;
        }

        GameObject botonObjeto = new GameObject("BotonVolver", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        botonObjeto.transform.SetParent(canvas, false);
        return botonObjeto.transform;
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

    private void ConfigurarBotonVolver(Transform botonTransform, Sprite sprite)
    {
        if (botonTransform == null)
        {
            return;
        }

        RectTransform rect = botonTransform.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(-610f, 42f);
        rect.sizeDelta = new Vector2(300f, 64f);

        botonTransform.gameObject.SetActive(true);
        botonTransform.SetAsLastSibling();

        Image imagen = botonTransform.GetComponent<Image>();
        if (sprite != null)
        {
            imagen.sprite = sprite;
        }
        imagen.type = Image.Type.Simple;
        imagen.preserveAspect = false;
        imagen.enabled = true;
        imagen.raycastTarget = true;

        Button boton = botonTransform.GetComponent<Button>();
        boton.enabled = true;
        boton.interactable = true;
        AsegurarAccionVolver(boton);

        CanvasRenderer canvasRenderer = botonTransform.GetComponent<CanvasRenderer>();
        if (canvasRenderer != null)
        {
            canvasRenderer.SetAlpha(1f);
        }

        OcultarContenidoAnterior(botonTransform);
        TextMeshProUGUI texto = ObtenerEtiquetaVolver(botonTransform);
        texto.gameObject.SetActive(true);
        texto.text = "VOLVER";
        texto.fontSize = 22;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 16;
        texto.fontSizeMax = 22;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = new Color(0.18f, 0.10f, 0.34f, 1f);
        texto.fontStyle = FontStyles.Bold;
        texto.raycastTarget = false;

        RectTransform textoRect = texto.GetComponent<RectTransform>();
        textoRect.anchorMin = Vector2.zero;
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = new Vector2(24f, 6f);
        textoRect.offsetMax = new Vector2(-24f, -6f);
        textoRect.localScale = Vector3.one;

        LectoAventuraButtonStyle.Aplicar(boton, imagen, texto, imagen.sprite, new Color(0.32f, 0.22f, 0.52f, 1f));
        imagen.color = new Color(0.78f, 0.68f, 0.92f, 1f);
    }

    private static void AsegurarAccionVolver(Button boton)
    {
        if (boton == null || TieneAccionPersistenteValida(boton))
        {
            return;
        }

        boton.onClick.RemoveAllListeners();
        boton.onClick.AddListener(() => SceneTransitionManager.LoadScene("Inicio"));
    }

    private static bool TieneAccionPersistenteValida(Button boton)
    {
        int cantidad = boton.onClick.GetPersistentEventCount();
        for (int i = 0; i < cantidad; i++)
        {
            if (boton.onClick.GetPersistentTarget(i) != null
                && !string.IsNullOrWhiteSpace(boton.onClick.GetPersistentMethodName(i)))
            {
                return true;
            }
        }

        return false;
    }

    private static void OcultarContenidoAnterior(Transform botonTransform)
    {
        foreach (Transform hijo in botonTransform)
        {
            if (hijo.name == NombreEtiquetaVolver)
            {
                continue;
            }

            hijo.gameObject.SetActive(false);
        }
    }

    private static TextMeshProUGUI ObtenerEtiquetaVolver(Transform botonTransform)
    {
        Transform etiqueta = botonTransform.Find(NombreEtiquetaVolver);
        if (etiqueta == null)
        {
            TextMeshProUGUI textoExistente = botonTransform.GetComponentInChildren<TextMeshProUGUI>(true);
            if (textoExistente != null)
            {
                etiqueta = textoExistente.transform;
                etiqueta.name = NombreEtiquetaVolver;
            }
            else
            {
                GameObject etiquetaObjeto = new GameObject(NombreEtiquetaVolver, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                etiquetaObjeto.transform.SetParent(botonTransform, false);
                etiqueta = etiquetaObjeto.transform;
            }
        }

        etiqueta.SetAsLastSibling();
        return etiqueta.GetComponent<TextMeshProUGUI>();
    }

    private static Sprite CargarSprite(string ruta)
    {
        Sprite sprite = Resources.Load<Sprite>(ruta);
        if (sprite != null)
        {
            return sprite;
        }

        Sprite[] sprites = Resources.LoadAll<Sprite>(ruta);
        return sprites != null && sprites.Length > 0 ? sprites[0] : null;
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
