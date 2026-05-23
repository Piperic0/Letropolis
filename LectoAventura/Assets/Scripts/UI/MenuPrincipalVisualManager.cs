using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuPrincipalVisualManager : MonoBehaviour
{
    private const string RutaBotonBase = "Imagenes/Portada/menu_boton_base";
    private const string NombreEtiquetaLimpia = "EtiquetaMenu";
    private static readonly Vector2 TamanoBotonMenu = new Vector2(380f, 72f);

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
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        Sprite spriteBoton = Resources.Load<Sprite>(RutaBotonBase);
        ConfigurarBoton(canvas.transform.Find("BotonModuloVisual"), "MODULO VISUAL", new Vector2(0f, -720f), TamanoBotonMenu, spriteBoton, new Color(0.70f, 0.88f, 0.58f, 1f), new Color(0.10f, 0.28f, 0.10f, 1f));
        ConfigurarBoton(canvas.transform.Find("BotonModuloEscuchar"), "MODULO ESCUCHAR", new Vector2(0f, -820f), TamanoBotonMenu, spriteBoton, new Color(1f, 0.78f, 0.52f, 1f), new Color(0.34f, 0.17f, 0.04f, 1f));
        ConfigurarBoton(canvas.transform.Find("BotonVolver"), "VOLVER", new Vector2(0f, -920f), TamanoBotonMenu, spriteBoton, new Color(0.78f, 0.68f, 0.92f, 1f), new Color(0.20f, 0.10f, 0.34f, 1f));
    }

    private void ConfigurarBoton(Transform botonTransform, string etiqueta, Vector2 posicion, Vector2 tamano, Sprite spriteBoton, Color colorBoton, Color colorTexto)
    {
        if (botonTransform == null)
        {
            return;
        }

        RectTransform rect = botonTransform.GetComponent<RectTransform>();
        Button boton = botonTransform.GetComponent<Button>();
        Image imagen = botonTransform.GetComponent<Image>();
        if (boton == null || imagen == null || rect == null)
        {
            return;
        }

        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        OcultarContenidoExtra(botonTransform);

        TextMeshProUGUI texto = ObtenerEtiquetaLimpia(botonTransform);
        if (texto != null)
        {
            texto.gameObject.SetActive(true);
            texto.text = etiqueta;
            texto.fontSize = 28;
            texto.enableAutoSizing = true;
            texto.fontSizeMin = 20;
            texto.fontSizeMax = 28;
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
        }

        LectoAventuraButtonStyle.Aplicar(boton, imagen, texto, spriteBoton, new Color(0.47f, 0.35f, 0.17f, 1f));
        imagen.color = colorBoton;

        InicioMenuButtonFeedback feedback = boton.GetComponent<InicioMenuButtonFeedback>();
        if (feedback != null)
        {
            feedback.Configurar(imagen, texto, null, null, null, LectoAventuraButtonStyle.HoverScale, LectoAventuraButtonStyle.PressedScale, LectoAventuraButtonStyle.AnimationSpeed);
        }
    }

    private static void OcultarContenidoExtra(Transform botonTransform)
    {
        foreach (Transform hijo in botonTransform)
        {
            if (hijo.name == NombreEtiquetaLimpia)
            {
                continue;
            }

            hijo.gameObject.SetActive(false);
        }
    }

    private static TextMeshProUGUI ObtenerEtiquetaLimpia(Transform botonTransform)
    {
        Transform etiqueta = botonTransform.Find(NombreEtiquetaLimpia);
        if (etiqueta == null)
        {
            GameObject etiquetaObjeto = new GameObject(NombreEtiquetaLimpia, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            etiquetaObjeto.transform.SetParent(botonTransform, false);
            etiqueta = etiquetaObjeto.transform;
        }

        etiqueta.SetAsLastSibling();
        return etiqueta.GetComponent<TextMeshProUGUI>();
    }
}
