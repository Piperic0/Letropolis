using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InicioMenuUXController : MonoBehaviour
{
    private const string RutaBotonBase = "Imagenes/Portada/menu_boton_base";
    private const string NombreEtiquetaLimpia = "EtiquetaInicio";

    [Header("Audio")]
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip confirmClip;

    [Header("Animacion")]
    [SerializeField] private float hoverScale = 1.045f;
    [SerializeField] private float pressedScale = 0.965f;
    [SerializeField] private float animationSpeed = 14f;

    private readonly struct DatosBoton
    {
        public readonly string nombre;
        public readonly string etiqueta;
        public readonly Color colorSombra;
        public readonly Color colorBoton;
        public readonly Color colorTexto;

        public DatosBoton(string nombre, string etiqueta, Color colorSombra, Color colorBoton, Color colorTexto)
        {
            this.nombre = nombre;
            this.etiqueta = etiqueta;
            this.colorSombra = colorSombra;
            this.colorBoton = colorBoton;
            this.colorTexto = colorTexto;
        }
    }

    private static readonly DatosBoton[] Botones =
    {
        new DatosBoton(
            "BotonEmpezar",
            "EMPEZAR",
            new Color(0.28f, 0.53f, 0.20f),
            new Color(0.70f, 0.88f, 0.58f),
            new Color(0.10f, 0.28f, 0.10f)),

        new DatosBoton(
            "BotonInstrucciones",
            "INSTRUCCIONES",
            new Color(0.70f, 0.44f, 0.18f),
            new Color(1.00f, 0.78f, 0.52f),
            new Color(0.34f, 0.17f, 0.04f)),

        new DatosBoton(
            "BotonSalir",
            "SALIR",
            new Color(0.44f, 0.30f, 0.62f),
            new Color(0.78f, 0.68f, 0.92f),
            new Color(0.20f, 0.10f, 0.34f)),
    };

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
        if (!Application.isPlaying)
        {
            return;
        }

        AplicarEstilo();
    }

    private void AplicarEstilo()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        OcultarOverlayIzquierdo(canvas.transform);

        Sprite spriteBase = CargarSprite(RutaBotonBase);
        foreach (DatosBoton datos in Botones)
        {
            Transform botonTransform = canvas.transform.Find(datos.nombre);
            if (botonTransform != null)
            {
                ConfigurarBoton(
                    botonTransform,
                    datos.etiqueta,
                    spriteBase,
                    datos.colorSombra,
                    datos.colorBoton,
                    datos.colorTexto);
            }
        }
    }

    private void ConfigurarBoton(
        Transform botonTransform,
        string etiqueta,
        Sprite sprite,
        Color colorSombra,
        Color colorBoton,
        Color colorTexto)
    {
        Button boton = botonTransform.GetComponent<Button>();
        Image imagen = botonTransform.GetComponent<Image>();
        RectTransform rect = botonTransform.GetComponent<RectTransform>();

        if (boton == null || imagen == null || rect == null)
        {
            return;
        }

        OcultarContenidoExtra(botonTransform);
        DesactivarRaycastEnHijos(botonTransform);

        botonTransform.SetAsLastSibling();
        boton.enabled = true;
        boton.interactable = true;
        rect.sizeDelta = LectoAventuraButtonStyle.TamanoPrincipal;

        TextMeshProUGUI texto = ObtenerOCrearEtiqueta(botonTransform);
        texto.gameObject.SetActive(true);
        texto.text = etiqueta;
        texto.fontSize = 26;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 18;
        texto.fontSizeMax = 26;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = colorTexto;
        texto.fontStyle = FontStyles.Bold;
        texto.raycastTarget = false;

        RectTransform textoRect = texto.GetComponent<RectTransform>();
        textoRect.anchorMin = Vector2.zero;
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = new Vector2(30f, 7f);
        textoRect.offsetMax = new Vector2(-30f, -7f);
        textoRect.localScale = Vector3.one;

        LectoAventuraButtonStyle.Aplicar(
            boton,
            imagen,
            texto,
            sprite,
            colorSombra,
            hoverClip,
            clickClip,
            confirmClip,
            hoverScale,
            pressedScale,
            animationSpeed);

        imagen.color = colorBoton;
        imagen.raycastTarget = true;
    }

    private void OcultarContenidoExtra(Transform padre)
    {
        foreach (Transform hijo in padre)
        {
            if (hijo.name != NombreEtiquetaLimpia)
            {
                hijo.gameObject.SetActive(false);
            }
        }
    }

    private static void OcultarOverlayIzquierdo(Transform canvas)
    {
        Transform overlay = canvas.Find("LeftCleanupOverlay");
        if (overlay != null)
        {
            overlay.gameObject.SetActive(false);
        }
    }

    private static void DesactivarRaycastEnHijos(Transform padre)
    {
        foreach (Graphic graphic in padre.GetComponentsInChildren<Graphic>(true))
        {
            if (graphic.transform != padre)
            {
                graphic.raycastTarget = false;
            }
        }
    }

    private static TextMeshProUGUI ObtenerOCrearEtiqueta(Transform padre)
    {
        Transform etiqueta = padre.Find(NombreEtiquetaLimpia);
        if (etiqueta == null)
        {
            GameObject objeto = new GameObject(NombreEtiquetaLimpia, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            objeto.transform.SetParent(padre, false);
            etiqueta = objeto.transform;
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
}
