using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultadosManager : MonoBehaviour
{
    private const string RutaFondo = "Imagenes/Portada/resultados_fondo";
    private const string RutaBotonBase = "Imagenes/Portada/menu_boton_base";
    private const string NombreFondo = "ImagenFondoResultados";

    private static readonly Vector2 TamanoBoton = new Vector2(320f, 72f);

    private static readonly Color ColorTextoPrincipal = new Color(0.08f, 0.18f, 0.36f, 1f);
    private static readonly Color ColorTextoSecundario = new Color(0.16f, 0.28f, 0.44f, 1f);
    private static readonly Color ColorTextoDestacado = new Color(0.06f, 0.42f, 0.18f, 1f);
    private static readonly Color ColorTextoAdvertencia = new Color(0.52f, 0.14f, 0.08f, 1f);
    private static readonly Color ColorTextoNivel = new Color(0.22f, 0.38f, 0.60f, 1f);

    public TextMeshProUGUI textoAciertos;
    public TextMeshProUGUI textoErrores;
    public TextMeshProUGUI textoMensaje;

    private void OnEnable()
    {
        if (Application.isPlaying)
        {
            AplicarVisualResultados();
        }
    }

    private void OnValidate()
    {
    }

    private void Start()
    {
        AplicarVisualResultados();

        if (!Application.isPlaying)
        {
            return;
        }

        if (textoAciertos == null || textoErrores == null || textoMensaje == null)
        {
            Debug.LogError("[ResultadosManager] Faltan referencias de texto en la escena.");
            return;
        }

        MostrarResultados();
    }

    private void MostrarResultados()
    {
        int aciertos = PlayerPrefs.GetInt(ProgresoJuego.AciertosKey, 0);
        int errores = PlayerPrefs.GetInt(ProgresoJuego.ErroresKey, 0);
        int totalPreguntas = PlayerPrefs.GetInt(ProgresoJuego.TotalPreguntasKey, 0);
        int preguntasConApoyo = PlayerPrefs.GetInt(ProgresoJuego.PreguntasConApoyoKey, 0);
        int nivelActual = PlayerPrefs.GetInt(ProgresoJuego.NivelActualKey, ProgresoJuego.NivelMinimo);
        int tiempoMs = PlayerPrefs.GetInt(ProgresoJuego.TiempoTotalMsKey, 0);
        string nombreModulo = PlayerPrefs.GetString(ProgresoJuego.UltimoModuloNombreKey, string.Empty);

        float porcentaje = totalPreguntas > 0 ? (float)aciertos / totalPreguntas : 0f;
        int porcentajeInt = Mathf.RoundToInt(porcentaje * 100f);
        bool perfecto = aciertos == totalPreguntas && totalPreguntas > 0;

        textoAciertos.text = totalPreguntas > 0
            ? $"Aciertos: {aciertos} de {totalPreguntas} ({porcentajeInt}%)"
            : $"Aciertos: {aciertos}";

        textoAciertos.color = porcentajeInt >= 80
            ? ColorTextoDestacado
            : porcentajeInt >= 50
                ? ColorTextoPrincipal
                : ColorTextoAdvertencia;

        string tiempoTexto = tiempoMs > 0
            ? $"  -  Tiempo: {Mathf.CeilToInt(tiempoMs / 1000f)} s"
            : string.Empty;

        textoErrores.text =
            $"Intentos fallidos: {errores}{tiempoTexto}\n" +
            $"Nivel alcanzado: {nivelActual} ({ProgresoJuego.ObtenerNombreNivel()})";

        textoMensaje.text = ConstruirMensaje(
            perfecto,
            porcentaje,
            preguntasConApoyo,
            nombreModulo);
    }

    private static string ConstruirMensaje(bool perfecto, float porcentaje, int conApoyo, string modulo)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        if (perfecto && conApoyo == 0)
        {
            sb.AppendLine("Excelente.\nTerminaste sin necesitar ayuda.");
        }
        else if (perfecto)
        {
            sb.AppendLine($"Muy bien.\nTerminaste con apoyo en {conApoyo} pregunta(s).");
        }
        else if (porcentaje >= 0.7f)
        {
            sb.AppendLine("Buen trabajo.\nCada intento te hace mejorar.");
        }
        else
        {
            sb.AppendLine("Sigue practicando.\nVas mejorando poco a poco.");
        }

        if (!string.IsNullOrEmpty(modulo))
        {
            string etiqueta = perfecto ? "completado" : "jugado";
            sb.AppendLine($"Modulo {etiqueta}: {modulo}.");
        }

        if (!perfecto && conApoyo > 0)
        {
            sb.AppendLine($"Necesitaste apoyo en {conApoyo} pregunta(s).");
        }

        string resumen = ProgresoJuego.ObtenerResumenAdaptativo();
        if (!string.IsNullOrEmpty(resumen))
        {
            sb.AppendLine(resumen);
        }

        return sb.ToString().TrimEnd();
    }

    private void AplicarVisualResultados()
    {
        AplicarFondo();
        OcultarTituloAnterior();
        ConfigurarTextos();
        ConfigurarBotones();
    }

    private void AplicarFondo()
    {
        Canvas canvas = BuscarCanvasDeEscena();
        Texture2D texturaFondo = Resources.Load<Texture2D>(RutaFondo);

        if (canvas == null || texturaFondo == null)
        {
            return;
        }

        Camera camara = Camera.main;
        if (camara != null)
        {
            camara.backgroundColor = new Color(0.46f, 0.74f, 0.74f, 1f);
        }

        Transform fondoTransform = canvas.transform.Find(NombreFondo);
        Image fondoImagen;
        RectTransform rect;

        if (fondoTransform == null)
        {
            GameObject fondo = new GameObject(NombreFondo, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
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

        fondoImagen.sprite = Sprite.Create(
            texturaFondo,
            new Rect(0f, 0f, texturaFondo.width, texturaFondo.height),
            new Vector2(0.5f, 0.5f),
            100f,
            0u,
            SpriteMeshType.FullRect,
            Vector4.zero,
            false);

        fondoImagen.type = Image.Type.Simple;
        fondoImagen.preserveAspect = false;
        fondoImagen.color = Color.white;
        fondoImagen.raycastTarget = false;
    }

    private void ConfigurarTextos()
    {
        ConfigurarTexto(
            textoAciertos,
            new Vector2(0f, 148f),
            new Vector2(620f, 58f),
            36,
            22,
            ColorTextoPrincipal,
            FontStyles.Bold,
            6f);

        ConfigurarTexto(
            textoErrores,
            new Vector2(0f, 72f),
            new Vector2(640f, 80f),
            26,
            18,
            ColorTextoSecundario,
            FontStyles.Bold,
            8f);

        ConfigurarTexto(
            textoMensaje,
            new Vector2(0f, -52f),
            new Vector2(660f, 185f),
            25,
            17,
            ColorTextoPrincipal,
            FontStyles.Bold,
            10f);
    }

    private static void ConfigurarTexto(
        TextMeshProUGUI texto,
        Vector2 posicion,
        Vector2 tamano,
        int fontSize,
        int fontSizeMin,
        Color color,
        FontStyles estilo,
        float lineSpacing = 8f)
    {
        if (texto == null)
        {
            return;
        }

        RectTransform rect = texto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;
        rect.localScale = Vector3.one;

        texto.gameObject.SetActive(true);
        texto.fontSize = fontSize;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = fontSizeMin;
        texto.fontSizeMax = fontSize;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = color;
        texto.fontStyle = estilo;
        texto.lineSpacing = lineSpacing;
        texto.raycastTarget = false;
        texto.overflowMode = TextOverflowModes.Overflow;

        Shadow sombra = texto.GetComponent<Shadow>();
        if (sombra == null)
        {
            sombra = texto.gameObject.AddComponent<Shadow>();
        }

        sombra.effectColor = new Color(1f, 1f, 1f, 0.55f);
        sombra.effectDistance = new Vector2(1f, -2f);
        sombra.useGraphicAlpha = false;
    }

    private void ConfigurarBotones()
    {
        Canvas canvas = BuscarCanvasDeEscena();
        if (canvas == null)
        {
            return;
        }

        Sprite spriteBoton = CargarSprite(RutaBotonBase);

        ConfigurarBoton(
            canvas.transform.Find("BotonReintentar"),
            "REINTENTAR",
            new Vector2(-170f, -285f),
            spriteBoton,
            new Color(0.68f, 0.90f, 0.55f, 1f),
            new Color(0.08f, 0.26f, 0.08f, 1f),
            new Color(0.24f, 0.50f, 0.16f, 1f));

        ConfigurarBoton(
            canvas.transform.Find("BotonVolverMenu"),
            "MENU",
            new Vector2(170f, -285f),
            spriteBoton,
            new Color(0.80f, 0.70f, 0.94f, 1f),
            new Color(0.18f, 0.08f, 0.32f, 1f),
            new Color(0.42f, 0.28f, 0.62f, 1f));
    }

    private static void ConfigurarBoton(Transform botonTransform, string etiqueta, Vector2 posicion, Sprite sprite, Color colorBoton, Color colorTexto, Color colorSombra)
    {
        if (botonTransform == null)
        {
            return;
        }

        RectTransform rect = botonTransform.GetComponent<RectTransform>();
        Button boton = botonTransform.GetComponent<Button>();
        Image imagen = botonTransform.GetComponent<Image>();
        TextMeshProUGUI texto = botonTransform.GetComponentInChildren<TextMeshProUGUI>(true);

        if (rect == null || boton == null || imagen == null || texto == null)
        {
            return;
        }

        botonTransform.gameObject.SetActive(true);
        botonTransform.SetAsLastSibling();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = TamanoBoton;
        rect.localScale = Vector3.one;

        texto.gameObject.SetActive(true);
        texto.text = etiqueta;
        texto.fontSize = 22;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 16;
        texto.fontSizeMax = 22;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = colorTexto;
        texto.fontStyle = FontStyles.Bold;
        texto.raycastTarget = false;

        RectTransform textoRect = texto.GetComponent<RectTransform>();
        textoRect.anchorMin = Vector2.zero;
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = new Vector2(20f, 6f);
        textoRect.offsetMax = new Vector2(-20f, -6f);
        textoRect.localScale = Vector3.one;

        boton.enabled = true;
        boton.interactable = true;

        LectoAventuraButtonStyle.Aplicar(boton, imagen, texto, sprite, colorSombra);
        imagen.color = colorBoton;
    }

    private static Canvas BuscarCanvasDeEscena()
    {
        Scene escena = SceneManager.GetActiveScene();
        GameObject[] raices = escena.GetRootGameObjects();

        foreach (GameObject raiz in raices)
        {
            foreach (Canvas canvas in raiz.GetComponentsInChildren<Canvas>(true))
            {
                if (canvas != null && canvas.gameObject.scene == escena && canvas.name != "FadeCanvas")
                {
                    return canvas;
                }
            }
        }

        return null;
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

    private static void OcultarTituloAnterior()
    {
        GameObject titulo = GameObject.Find("TituloResultados");
        if (titulo != null)
        {
            titulo.SetActive(false);
        }
    }
}
