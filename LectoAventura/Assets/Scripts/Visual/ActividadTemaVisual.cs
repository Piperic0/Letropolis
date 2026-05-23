using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class ActividadTemaVisual
{
    private const string RutaFondo = "Imagenes/Actividades/actividad_fondo";
    private const string RutaBotonRespuesta = "Imagenes/Actividades/actividad_boton_respuesta";
    private const string RutaBotonAccion = "Imagenes/Actividades/actividad_boton_accion";
    private const string RutaBotonVolver = "Imagenes/Actividades/actividad_boton_volver";

    public static void AplicarFondo(Canvas canvas, Camera camara, string nombreObjeto)
    {
        AplicarFondoDesdeRuta(canvas, camara, nombreObjeto, RutaFondo, new Color(0.4f, 0.77f, 0.95f, 1f));
    }

    public static void AplicarFondoDesdeRuta(Canvas canvas, Camera camara, string nombreObjeto, string rutaFondo, Color colorCamara)
    {
        if (canvas == null || camara == null)
        {
            return;
        }

        Texture2D texturaFondo = Resources.Load<Texture2D>(rutaFondo);
        if (texturaFondo == null)
        {
            return;
        }

        camara.backgroundColor = colorCamara;

        Transform fondoTransform = canvas.transform.Find(nombreObjeto);
        Image fondoImagen;
        RectTransform rect;

        if (fondoTransform == null)
        {
            GameObject fondo = new GameObject(nombreObjeto, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fondo.transform.SetParent(canvas.transform, false);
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

        fondoImagen.sprite = CrearSprite(texturaFondo);
        fondoImagen.type = Image.Type.Simple;
        fondoImagen.preserveAspect = false;
        fondoImagen.color = Color.white;
        fondoImagen.raycastTarget = false;
    }

    public static void OcultarElemento(Transform padre, string nombre)
    {
        if (padre == null)
        {
            return;
        }

        Transform elemento = padre.Find(nombre);
        if (elemento != null)
        {
            elemento.gameObject.SetActive(false);
        }
    }

    public static void ConfigurarTitulo(TextMeshProUGUI texto, string contenido)
    {
        if (texto == null)
        {
            return;
        }

        ConfigurarRect(texto.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -82f), new Vector2(760f, 92f));
        texto.text = contenido;
        texto.fontSize = 44;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 28;
        texto.fontSizeMax = 46;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = new Color(0.1f, 0.27f, 0.58f, 1f);
        texto.fontStyle = FontStyles.Bold;
    }

    public static void ConfigurarPregunta(TextMeshProUGUI texto)
    {
        if (texto == null)
        {
            return;
        }

        ConfigurarRect(texto.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -260f), new Vector2(780f, 124f));
        texto.fontSize = 30;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 24;
        texto.fontSizeMax = 34;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = new Color(0.14f, 0.28f, 0.53f, 1f);
        texto.fontStyle = FontStyles.Bold;
    }

    public static void ConfigurarConsigna(TextMeshProUGUI texto)
    {
        if (texto == null)
        {
            return;
        }

        ConfigurarRect(texto.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -248f), new Vector2(800f, 112f));
        texto.fontSize = 28;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 22;
        texto.fontSizeMax = 32;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = new Color(0.14f, 0.28f, 0.53f, 1f);
        texto.fontStyle = FontStyles.Bold;
    }

    public static void ConfigurarRetroalimentacion(TextMeshProUGUI texto, Vector2 posicion)
    {
        if (texto == null)
        {
            return;
        }

        ConfigurarRect(texto.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), posicion, new Vector2(780f, 88f));
        texto.fontSize = 25;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 20;
        texto.fontSizeMax = 28;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = new Color(0.15f, 0.33f, 0.57f, 1f);
        texto.fontStyle = FontStyles.Bold;
    }

    public static void ConfigurarBotonRespuesta(Button boton, TextMeshProUGUI texto, Vector2 posicion)
    {
        ConfigurarBoton(boton, texto, RutaBotonRespuesta, posicion, new Vector2(258f, 104f), 42, new Color(0.13f, 0.29f, 0.55f, 1f));
    }

    public static void ConfigurarBotonAccion(Button boton, TextMeshProUGUI texto, Vector2 posicion, string colorTextoHex = "#FFFFFF")
    {
        ColorUtility.TryParseHtmlString(colorTextoHex, out Color colorTexto);
        ConfigurarBoton(boton, texto, RutaBotonAccion, posicion, new Vector2(356f, 96f), 34, colorTexto);
    }

    public static void ConfigurarBotonVolver(Button boton, TextMeshProUGUI texto, Vector2 posicion)
    {
        ConfigurarBoton(boton, texto, RutaBotonVolver, posicion, new Vector2(326f, 88f), 28, Color.white);
    }

    private static void ConfigurarBoton(Button boton, TextMeshProUGUI texto, string rutaSprite, Vector2 posicion, Vector2 tamano, int tamanioFuente, Color colorTexto)
    {
        if (boton == null)
        {
            return;
        }

        boton.gameObject.SetActive(true);
        boton.transform.SetAsLastSibling();
        boton.enabled = true;
        boton.interactable = true;

        RectTransform rect = boton.GetComponent<RectTransform>();
        ConfigurarRect(rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), posicion, tamano);

        Texture2D textura = Resources.Load<Texture2D>(rutaSprite);
        Sprite sprite = null;
        if (textura != null)
        {
            sprite = CrearSprite(textura);
        }

        if (texto == null)
        {
            Image imagenSinTexto = boton.GetComponent<Image>();
            LectoAventuraButtonStyle.Aplicar(boton, imagenSinTexto, null, sprite, new Color(0.08f, 0.28f, 0.58f, 1f));
            if (imagenSinTexto != null)
            {
                imagenSinTexto.enabled = true;
                imagenSinTexto.raycastTarget = true;
                imagenSinTexto.color = Color.white;
            }
            return;
        }

        texto.gameObject.SetActive(true);
        texto.transform.SetAsLastSibling();
        ConfigurarRect(texto.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        texto.fontSize = tamanioFuente;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = Mathf.Max(18, tamanioFuente - 10);
        texto.fontSizeMax = tamanioFuente;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = colorTexto;
        texto.fontStyle = FontStyles.Bold;

        Image imagen = boton.GetComponent<Image>();
        LectoAventuraButtonStyle.Aplicar(boton, imagen, texto, sprite, new Color(0.08f, 0.28f, 0.58f, 1f));
        if (imagen != null)
        {
            imagen.enabled = true;
            imagen.raycastTarget = true;
            imagen.color = Color.white;
        }
    }

    private static void ConfigurarRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 posicion, Vector2 tamano)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;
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
