using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ModuloVisualSeleccionarManager : MonoBehaviour
{
    private const int TotalPreguntasActividad = ProgresoJuego.TotalPreguntasDemo;
    private const string NombreEscenaModulo = "ModuloVisualSeleccionar";
    private const string NombreModulo = "Modulo Visual";
    private const string NombreFondoVisual = "ImagenFondoActividad";
    private const string RutaFondoModuloVisual = "Imagenes/Actividades/modulo_visual_usuario";
    private const string NombreTemporizador = "TemporizadorVisual";

    [System.Serializable]
    public class Pregunta
    {
        public string enunciado;
        public string opcionA;
        public string opcionB;
        public string correcta;
        public string silaba;
    }

    public TextMeshProUGUI textoPregunta;
    public TextMeshProUGUI textoRetroalimentacion;
    public Button botonOpcionA;
    public Button botonOpcionB;
    public TextMeshProUGUI textoBotonA;
    public TextMeshProUGUI textoBotonB;

    private Pregunta[] preguntas;
    private Button botonReiniciar;
    private TextMeshProUGUI textoBotonReiniciar;
    private int indicePregunta;
    private int aciertos;
    private int errores;
    private int erroresEnPregunta;
    private int preguntasConApoyo;
    private float inicioPregunta;
    private float tiempoLimitePregunta;
    private float tiempoRestantePregunta;
    private bool primerIntentoEnPregunta;
    private bool temporizadorActivo;
    private bool temporizadorDisponible;
    private Image barraTiempo;
    private TextMeshProUGUI textoTiempo;

    private void Update()
    {
        if (!Application.isPlaying || !temporizadorActivo || !temporizadorDisponible)
        {
            return;
        }

        tiempoRestantePregunta -= Time.unscaledDeltaTime;
        ActualizarTemporizadorVisual();

        if (tiempoRestantePregunta <= 0f)
        {
            ManejarTiempoAgotado();
        }
    }

    void Start()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        AplicarTemaVisual();

        if (!TieneReferenciasObligatorias())
        {
            Debug.LogError("ModuloVisualSeleccionarManager no tiene todas las referencias de UI asignadas.");
            enabled = false;
            return;
        }

        AsegurarBotonesDeRespuesta();

        preguntas = CrearPreguntasPorNivel();

        indicePregunta = 0;
        aciertos = 0;
        errores = 0;
        preguntasConApoyo = 0;

        MostrarPregunta();
    }

    private void OnEnable()
    {
        if (Application.isPlaying)
        {
            AplicarTemaVisual();
        }
    }

    private void OnValidate()
    {
    }

    private void AplicarTemaVisual()
    {
        Canvas canvas = BuscarCanvasDeEscena();
        Camera camara = Camera.main;
        string nombreEscena = SceneManager.GetActiveScene().name;
        bool esModuloVisual = nombreEscena == "ModuloVisualSeleccionar";
        bool usaTemaVisualInfantil = esModuloVisual;

        if (canvas == null || camara == null)
        {
            return;
        }

        if (esModuloVisual)
        {
            ActividadTemaVisual.AplicarFondoDesdeRuta(canvas, camara, NombreFondoVisual, RutaFondoModuloVisual, new Color(0.18f, 0.52f, 0.84f, 1f));
        }
        else
        {
            return;
        }

        TextMeshProUGUI tituloActividad = canvas.transform.Find("TituloActividad")?.GetComponent<TextMeshProUGUI>();

        if (usaTemaVisualInfantil)
        {
            if (tituloActividad != null)
            {
                tituloActividad.text = string.Empty;
                tituloActividad.color = new Color(1f, 1f, 1f, 0f);
                tituloActividad.gameObject.SetActive(false);
            }

            ActividadTemaVisual.ConfigurarPregunta(textoPregunta);
            if (textoPregunta != null)
            {
                textoPregunta.rectTransform.anchoredPosition = esModuloVisual
                    ? new Vector2(0f, -372f)
                    : new Vector2(0f, -298f);
                textoPregunta.rectTransform.sizeDelta = esModuloVisual
                    ? new Vector2(650f, 180f)
                    : new Vector2(700f, 84f);
                textoPregunta.fontSize = esModuloVisual ? 36 : 24;
                textoPregunta.fontSizeMin = esModuloVisual ? 22 : 20;
                textoPregunta.fontSizeMax = esModuloVisual ? 62 : 26;
                textoPregunta.lineSpacing = esModuloVisual ? 8f : 0f;
                textoPregunta.color = new Color(0.10f, 0.22f, 0.42f, 1f);
            }

            ActividadTemaVisual.ConfigurarRetroalimentacion(
                textoRetroalimentacion,
                esModuloVisual ? new Vector2(0f, -586f) : new Vector2(0f, -548f));
            if (textoRetroalimentacion != null)
            {
                textoRetroalimentacion.rectTransform.sizeDelta = esModuloVisual
                    ? new Vector2(640f, 38f)
                    : new Vector2(520f, 56f);
                textoRetroalimentacion.fontSize = esModuloVisual ? 17 : 18;
                textoRetroalimentacion.fontSizeMin = 13;
                textoRetroalimentacion.fontSizeMax = esModuloVisual ? 18 : 20;
            }

            ActividadTemaVisual.ConfigurarBotonRespuesta(
                botonOpcionA,
                textoBotonA,
                esModuloVisual ? new Vector2(-182f, -535f) : new Vector2(-150f, -435f));
            if (botonOpcionA != null)
            {
                botonOpcionA.GetComponent<RectTransform>().sizeDelta = esModuloVisual
                    ? new Vector2(320f, 80f)
                    : new Vector2(250f, 80f);
            }
            if (textoBotonA != null)
            {
                textoBotonA.fontSize = esModuloVisual ? 46 : 30;
                textoBotonA.fontSizeMin = esModuloVisual ? 34 : 22;
                textoBotonA.fontSizeMax = esModuloVisual ? 48 : 30;
                textoBotonA.color = esModuloVisual ? new Color(0.24f, 0.13f, 0.02f, 1f) : new Color(0.12f, 0.20f, 0.42f, 1f);
            }
            if (esModuloVisual)
            {
                AplicarColorBoton(botonOpcionA, textoBotonA, new Color(1f, 0.82f, 0.46f, 1f), new Color(0.72f, 0.48f, 0.16f, 1f), new Color(0.24f, 0.13f, 0.02f, 1f));
            }

            ActividadTemaVisual.ConfigurarBotonRespuesta(
                botonOpcionB,
                textoBotonB,
                esModuloVisual ? new Vector2(182f, -535f) : new Vector2(150f, -435f));
            if (botonOpcionB != null)
            {
                botonOpcionB.GetComponent<RectTransform>().sizeDelta = esModuloVisual
                    ? new Vector2(320f, 80f)
                    : new Vector2(250f, 80f);
            }
            if (textoBotonB != null)
            {
                textoBotonB.fontSize = esModuloVisual ? 46 : 30;
                textoBotonB.fontSizeMin = esModuloVisual ? 34 : 22;
                textoBotonB.fontSizeMax = esModuloVisual ? 48 : 30;
                textoBotonB.color = esModuloVisual ? new Color(0.07f, 0.22f, 0.34f, 1f) : new Color(0.12f, 0.20f, 0.42f, 1f);
            }
            if (esModuloVisual)
            {
                AplicarColorBoton(botonOpcionB, textoBotonB, new Color(0.58f, 0.82f, 0.92f, 1f), new Color(0.24f, 0.50f, 0.66f, 1f), new Color(0.07f, 0.22f, 0.34f, 1f));
            }
        }
        else
        {
            if (tituloActividad != null)
            {
                tituloActividad.gameObject.SetActive(true);
            }

            ActividadTemaVisual.ConfigurarTitulo(tituloActividad, "Actividad de Letras");
            ActividadTemaVisual.ConfigurarPregunta(textoPregunta);
            ActividadTemaVisual.ConfigurarRetroalimentacion(textoRetroalimentacion, new Vector2(0f, -520f));
            ActividadTemaVisual.ConfigurarBotonRespuesta(botonOpcionA, textoBotonA, new Vector2(-155f, -390f));
            ActividadTemaVisual.ConfigurarBotonRespuesta(botonOpcionB, textoBotonB, new Vector2(155f, -390f));
        }

        Button botonVolver = GameObject.Find("BotonVolverMenu")?.GetComponent<Button>();
        TextMeshProUGUI textoVolver = botonVolver != null
            ? botonVolver.GetComponentInChildren<TextMeshProUGUI>(true)
            : null;

        if (usaTemaVisualInfantil)
        {
            ActividadTemaVisual.ConfigurarBotonVolver(
                botonVolver,
                textoVolver,
                esModuloVisual ? new Vector2(155f, -665f) : new Vector2(0f, -648f));
            if (botonVolver != null)
            {
                botonVolver.GetComponent<RectTransform>().sizeDelta = esModuloVisual
                    ? new Vector2(280f, 60f)
                    : new Vector2(260f, 64f);
            }
            if (textoVolver != null)
            {
                if (esModuloVisual)
                {
                    textoVolver.text = "Volver al menu";
                }

                textoVolver.fontSize = esModuloVisual ? 23 : 20;
                textoVolver.fontSizeMin = esModuloVisual ? 16 : 15;
                textoVolver.fontSizeMax = esModuloVisual ? 22 : 20;
                textoVolver.color = new Color(0.20f, 0.10f, 0.34f, 1f);
            }
            if (esModuloVisual)
            {
                AplicarColorBoton(botonVolver, textoVolver, new Color(0.78f, 0.68f, 0.92f, 1f), new Color(0.44f, 0.30f, 0.62f, 1f), new Color(0.20f, 0.10f, 0.34f, 1f));
            }

            AsegurarBotonReiniciar(canvas.transform);
            ActividadTemaVisual.ConfigurarBotonAccion(
                botonReiniciar,
                textoBotonReiniciar,
                esModuloVisual ? new Vector2(-155f, -665f) : new Vector2(0f, -588f));
            if (botonReiniciar != null)
            {
                botonReiniciar.GetComponent<RectTransform>().sizeDelta = esModuloVisual
                    ? new Vector2(280f, 60f)
                    : new Vector2(260f, 64f);
            }
            if (textoBotonReiniciar != null)
            {
                textoBotonReiniciar.text = "Reiniciar";
                textoBotonReiniciar.fontSize = esModuloVisual ? 23 : 20;
                textoBotonReiniciar.fontSizeMin = esModuloVisual ? 16 : 15;
                textoBotonReiniciar.fontSizeMax = esModuloVisual ? 22 : 20;
                textoBotonReiniciar.color = new Color(0.10f, 0.28f, 0.10f, 1f);
            }
            if (esModuloVisual)
            {
                AplicarColorBoton(botonReiniciar, textoBotonReiniciar, new Color(0.70f, 0.88f, 0.58f, 1f), new Color(0.28f, 0.53f, 0.20f, 1f), new Color(0.10f, 0.28f, 0.10f, 1f));
            }
        }
        else
        {
            ActividadTemaVisual.ConfigurarBotonVolver(botonVolver, textoVolver, new Vector2(0f, -648f));
            AsegurarBotonReiniciar(canvas.transform);
            ActividadTemaVisual.ConfigurarBotonAccion(botonReiniciar, textoBotonReiniciar, new Vector2(0f, -548f));
        }

        ConfigurarTemporizadorVisual(canvas.transform, esModuloVisual);
    }

    private static void AplicarColorBoton(Button boton, TextMeshProUGUI texto, Color colorBase, Color colorSombra, Color colorTexto)
    {
        if (boton == null)
        {
            return;
        }

        Image imagen = boton.GetComponent<Image>();
        if (imagen != null)
        {
            imagen.color = colorBase;
        }

        Shadow sombra = boton.GetComponent<Shadow>();
        if (sombra == null)
        {
            sombra = boton.gameObject.AddComponent<Shadow>();
        }

        sombra.effectColor = new Color(colorSombra.r, colorSombra.g, colorSombra.b, 0.46f);
        sombra.effectDistance = new Vector2(0f, -7f);
        sombra.useGraphicAlpha = false;

        if (texto != null)
        {
            texto.color = colorTexto;
            texto.fontStyle = FontStyles.Bold;
        }

        InicioMenuButtonFeedback feedback = boton.GetComponent<InicioMenuButtonFeedback>();
        if (feedback != null)
        {
            feedback.Configurar(imagen, texto, null, null, null, LectoAventuraButtonStyle.HoverScale, LectoAventuraButtonStyle.PressedScale, LectoAventuraButtonStyle.AnimationSpeed);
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

    void MostrarPregunta()
    {
        if (preguntas == null || preguntas.Length == 0)
        {
            return;
        }

        if (indicePregunta >= TotalPreguntasActividad)
        {
            GuardarResultados();
            SceneTransitionManager.LoadScene("FinActividad");
            return;
        }

        primerIntentoEnPregunta = true;
        erroresEnPregunta = 0;

        Pregunta preguntaActual = ObtenerPreguntaActual();
        bool esModuloVisual = SceneManager.GetActiveScene().name == "ModuloVisualSeleccionar";
        textoPregunta.text = esModuloVisual
            ? CrearEnunciadoVisual(preguntaActual)
            : $"Nivel {ProgresoJuego.NivelActual} - Pregunta {indicePregunta + 1} de {TotalPreguntasActividad}\n{preguntaActual.enunciado}";
        textoBotonA.text = esModuloVisual ? preguntaActual.opcionA.ToUpperInvariant() : preguntaActual.opcionA;
        textoBotonB.text = esModuloVisual ? preguntaActual.opcionB.ToUpperInvariant() : preguntaActual.opcionB;
        textoRetroalimentacion.text = esModuloVisual ? "Observa el modelo y elige la misma letra." : "Escoge la opcion correcta.";
        textoRetroalimentacion.color = esModuloVisual ? new Color(0.12f, 0.24f, 0.48f, 1f) : Color.white;
        RestablecerColoresBotonesRespuesta();
        inicioPregunta = Time.unscaledTime;
        IniciarTemporizador();

        CambiarEstadoBotones(true);
    }

    public void ResponderOpcionA()
    {
        if (textoBotonA == null)
        {
            return;
        }

        ValidarRespuesta(textoBotonA.text);
    }

    public void ResponderOpcionB()
    {
        if (textoBotonB == null)
        {
            return;
        }

        ValidarRespuesta(textoBotonB.text);
    }

    void ValidarRespuesta(string respuesta)
    {
        if (preguntas == null || indicePregunta < 0 || indicePregunta >= TotalPreguntasActividad)
        {
            return;
        }

        Pregunta preguntaActual = ObtenerPreguntaActual();
        bool esCorrecta = string.Equals(respuesta, preguntaActual.correcta, System.StringComparison.OrdinalIgnoreCase);
        float tiempoUsado = Time.unscaledTime - inicioPregunta;

        if (esCorrecta)
        {
            temporizadorActivo = false;
            string cambioNivel = ProgresoJuego.RegistrarRespuesta(true, tiempoUsado);
            textoRetroalimentacion.text = CrearMensajeRetroalimentacion(true, cambioNivel, primerIntentoEnPregunta);
            textoRetroalimentacion.color = new Color(0.73f, 1f, 0.73f);

            aciertos++;
            CambiarEstadoBotones(false);

            CancelInvoke(nameof(MostrarPregunta));
            indicePregunta++;
            Invoke(nameof(MostrarPregunta), 1.4f);
            return;
        }

        if (primerIntentoEnPregunta)
        {
            preguntasConApoyo++;
        }

        string cambio = ProgresoJuego.RegistrarRespuesta(false, tiempoUsado);
        textoRetroalimentacion.text = CrearMensajeRetroalimentacion(false, cambio, false);
        textoRetroalimentacion.color = new Color(1f, 0.86f, 0.5f);
        errores++;
        erroresEnPregunta++;
        primerIntentoEnPregunta = false;

        if (erroresEnPregunta >= 2)
        {
            ResaltarOpcionCorrecta(preguntaActual.correcta);
        }
    }

    void GuardarResultados()
    {
        ProgresoJuego.GuardarResultadoModulo(aciertos, errores, TotalPreguntasActividad, preguntasConApoyo, NombreEscenaModulo, NombreModulo);
    }

    private void IniciarTemporizador()
    {
        temporizadorDisponible = SceneManager.GetActiveScene().name == "ModuloVisualSeleccionar";
        temporizadorActivo = temporizadorDisponible;

        if (!temporizadorDisponible)
        {
            return;
        }

        tiempoLimitePregunta = ObtenerTiempoPorNivel();
        tiempoRestantePregunta = tiempoLimitePregunta;
        ActualizarTemporizadorVisual();
    }

    private float ObtenerTiempoPorNivel()
    {
        return ProgresoJuego.ObtenerTiempoLimitePorNivel();
    }

    private void ActualizarTemporizadorVisual()
    {
        float progreso = tiempoLimitePregunta <= 0f
            ? 0f
            : Mathf.Clamp01(tiempoRestantePregunta / tiempoLimitePregunta);

        if (barraTiempo != null)
        {
            barraTiempo.fillAmount = progreso;
            barraTiempo.color = progreso > 0.55f
                ? new Color(0.62f, 0.86f, 0.45f, 1f)
                : progreso > 0.25f
                    ? new Color(1f, 0.78f, 0.38f, 1f)
                    : new Color(0.94f, 0.42f, 0.44f, 1f);
        }

        if (textoTiempo != null)
        {
            int segundos = Mathf.CeilToInt(Mathf.Max(0f, tiempoRestantePregunta));
            textoTiempo.text = $"{segundos}s";
        }
    }

    private void ManejarTiempoAgotado()
    {
        temporizadorActivo = false;
        CambiarEstadoBotones(false);

        if (primerIntentoEnPregunta)
        {
            preguntasConApoyo++;
        }

        string cambio = ProgresoJuego.RegistrarRespuesta(false, 0f);
        errores++;
        primerIntentoEnPregunta = false;

        if (textoRetroalimentacion != null)
        {
            textoRetroalimentacion.text = cambio == "baja"
                ? "Se acabo el tiempo.\nBajamos un nivel para practicar mejor."
                : "Se acabo el tiempo. Vamos con otra.";
            textoRetroalimentacion.color = new Color(1f, 0.86f, 0.5f);
        }

        CancelInvoke(nameof(MostrarPregunta));
        indicePregunta++;
        Invoke(nameof(MostrarPregunta), 1.4f);
    }

    void CambiarEstadoBotones(bool estado)
    {
        if (botonOpcionA != null)
        {
            botonOpcionA.interactable = estado;
        }

        if (botonOpcionB != null)
        {
            botonOpcionB.interactable = estado;
        }
    }

    private bool TieneReferenciasObligatorias()
    {
        return textoPregunta != null
            && textoRetroalimentacion != null
            && botonOpcionA != null
            && botonOpcionB != null
            && textoBotonA != null
            && textoBotonB != null;
    }

    private void AsegurarBotonesDeRespuesta()
    {
        if (!TieneAccionPersistenteValida(botonOpcionA))
        {
            botonOpcionA.onClick.AddListener(ResponderOpcionA);
        }

        if (!TieneAccionPersistenteValida(botonOpcionB))
        {
            botonOpcionB.onClick.AddListener(ResponderOpcionB);
        }

        if (botonReiniciar != null)
        {
            botonReiniciar.onClick.RemoveAllListeners();
            botonReiniciar.onClick.AddListener(ReiniciarActividad);
        }
    }

    private Pregunta[] CrearPreguntasPorNivel()
    {
        return new Pregunta[]
        {
            new Pregunta { enunciado = "Busca la letra igual al modelo", opcionA = "b", opcionB = "d", correcta = "b" },
            new Pregunta { enunciado = "Busca la letra igual al modelo", opcionA = "d", opcionB = "b", correcta = "d" },
            new Pregunta { enunciado = "Busca la letra igual al modelo", opcionA = "p", opcionB = "q", correcta = "p" },
            new Pregunta { enunciado = "Busca la letra igual al modelo", opcionA = "q", opcionB = "p", correcta = "q" },
            new Pregunta { enunciado = "Elige la letra inicial de la silaba", opcionA = "b", opcionB = "d", correcta = "b", silaba = "ba" },
            new Pregunta { enunciado = "Elige la letra inicial de la silaba", opcionA = "d", opcionB = "b", correcta = "d", silaba = "da" },
            new Pregunta { enunciado = "Elige la letra inicial de la silaba", opcionA = "p", opcionB = "q", correcta = "p", silaba = "pa" },
            new Pregunta { enunciado = "Elige la letra inicial de la silaba", opcionA = "q", opcionB = "p", correcta = "q", silaba = "que" },
            new Pregunta { enunciado = "Con que letra empieza esta palabra?", opcionA = "b", opcionB = "d", correcta = "b", silaba = "boca" },
            new Pregunta { enunciado = "Con que letra empieza esta palabra?", opcionA = "d", opcionB = "b", correcta = "d", silaba = "dedo" },
            new Pregunta { enunciado = "Con que letra empieza esta palabra?", opcionA = "p", opcionB = "q", correcta = "p", silaba = "pato" },
            new Pregunta { enunciado = "Con que letra empieza esta palabra?", opcionA = "q", opcionB = "p", correcta = "q", silaba = "queso" }
        };
    }

    private Pregunta ObtenerPreguntaActual()
    {
        int nivel = ProgresoJuego.NivelActual;
        int offset = (nivel - 1) * 4;
        int indice = offset + (indicePregunta % 4);
        indice = Mathf.Clamp(indice, 0, preguntas.Length - 1);
        return preguntas[indice];
    }

    private string CrearEnunciadoVisual(Pregunta pregunta)
    {
        string instruccion = "<size=26><b>Selecciona la letra correcta</b></size>";
        string modelo = $"<size=68><b><color=#2D4F91>{pregunta.correcta.ToUpperInvariant()}</color></b></size>";

        if (!string.IsNullOrEmpty(pregunta.silaba))
        {
            int nivel = ProgresoJuego.NivelActual;
            string etiqueta = nivel == 2 ? "Silaba" : "Palabra";
            string pista = $"<size=26><color=#555555>{etiqueta}: <b>{pregunta.silaba}</b></color></size>";
            return $"{instruccion}\n\n{modelo}\n\n{pista}";
        }

        return $"{instruccion}\n\n{modelo}";
    }

    private void ResaltarOpcionCorrecta(string correcta)
    {
        foreach (Button boton in ObtenerBotonesRespuesta())
        {
            if (boton == null)
            {
                continue;
            }

            TextMeshProUGUI texto = boton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (string.Equals(texto != null ? texto.text : string.Empty, correcta, System.StringComparison.OrdinalIgnoreCase))
            {
                Image imagen = boton.GetComponent<Image>();
                if (imagen != null)
                {
                    imagen.color = new Color(1f, 0.95f, 0.6f, 1f);
                }

                break;
            }
        }
    }

    private Button[] ObtenerBotonesRespuesta()
    {
        return new[] { botonOpcionA, botonOpcionB };
    }

    private void RestablecerColoresBotonesRespuesta()
    {
        AplicarColorBoton(botonOpcionA, textoBotonA, new Color(1f, 0.82f, 0.46f, 1f), new Color(0.72f, 0.48f, 0.16f, 1f), new Color(0.24f, 0.13f, 0.02f, 1f));
        AplicarColorBoton(botonOpcionB, textoBotonB, new Color(0.58f, 0.82f, 0.92f, 1f), new Color(0.24f, 0.50f, 0.66f, 1f), new Color(0.07f, 0.22f, 0.34f, 1f));
    }

    private static string CrearMensajeRetroalimentacion(bool correcta, string cambioNivel, bool primerIntento)
    {
        string mensaje = correcta
            ? primerIntento ? "Muy bien. Lo hiciste excelente." : "Bien hecho. Lo lograste con apoyo."
            : "Casi. Intenta otra vez con calma.";

        if (cambioNivel == "sube")
        {
            return $"{mensaje}\nSubiste de nivel.";
        }

        if (cambioNivel == "baja")
        {
            return $"{mensaje}\nBajamos un nivel para practicar mejor.";
        }

        return mensaje;
    }

    private void ReiniciarActividad()
    {
        CancelInvoke(nameof(MostrarPregunta));
        indicePregunta = 0;
        aciertos = 0;
        errores = 0;
        preguntasConApoyo = 0;
        ProgresoJuego.ReiniciarSesion();
        MostrarPregunta();
    }

    private void AsegurarBotonReiniciar(Transform canvas)
    {
        if (canvas == null)
        {
            return;
        }

        if (botonReiniciar == null)
        {
            Transform existente = canvas.Find("BotonReiniciar");
            GameObject objeto = existente != null
                ? existente.gameObject
                : new GameObject("BotonReiniciar", typeof(RectTransform), typeof(Image), typeof(Button));

            if (existente == null)
            {
                objeto.transform.SetParent(canvas, false);
            }

            botonReiniciar = objeto.GetComponent<Button>();
            textoBotonReiniciar = objeto.GetComponentInChildren<TextMeshProUGUI>(true);
            if (textoBotonReiniciar == null)
            {
                GameObject textoObjeto = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                textoObjeto.transform.SetParent(objeto.transform, false);
                textoBotonReiniciar = textoObjeto.GetComponent<TextMeshProUGUI>();
                textoBotonReiniciar.font = TMP_Settings.defaultFontAsset;
            }
        }

        if (Application.isPlaying)
        {
            botonReiniciar.onClick.RemoveAllListeners();
            botonReiniciar.onClick.AddListener(ReiniciarActividad);
        }
    }

    private void ConfigurarTemporizadorVisual(Transform canvas, bool mostrar)
    {
        if (canvas == null)
        {
            return;
        }

        Transform existente = canvas.Find(NombreTemporizador);
        if (!mostrar && existente == null)
        {
            temporizadorDisponible = false;
            return;
        }

        GameObject contenedor = existente != null
            ? existente.gameObject
            : new GameObject(NombreTemporizador, typeof(RectTransform));

        if (existente == null)
        {
            contenedor.transform.SetParent(canvas, false);
        }

        contenedor.SetActive(mostrar);
        temporizadorDisponible = mostrar;

        RectTransform rect = contenedor.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -330f);
        rect.sizeDelta = new Vector2(290f, 24f);

        Image fondo = AsegurarImagen(contenedor.transform, "FondoTiempo");
        RectTransform fondoRect = fondo.GetComponent<RectTransform>();
        fondoRect.anchorMin = Vector2.zero;
        fondoRect.anchorMax = Vector2.one;
        fondoRect.offsetMin = Vector2.zero;
        fondoRect.offsetMax = Vector2.zero;
        fondo.color = new Color(1f, 0.98f, 0.92f, 0.98f);
        fondo.raycastTarget = false;

        barraTiempo = AsegurarImagen(contenedor.transform, "BarraTiempo");
        RectTransform barraRect = barraTiempo.GetComponent<RectTransform>();
        barraRect.anchorMin = Vector2.zero;
        barraRect.anchorMax = Vector2.one;
        barraRect.offsetMin = new Vector2(8f, 6f);
        barraRect.offsetMax = new Vector2(-52f, -6f);
        barraTiempo.type = Image.Type.Filled;
        barraTiempo.fillMethod = Image.FillMethod.Horizontal;
        barraTiempo.fillOrigin = (int)Image.OriginHorizontal.Left;
        barraTiempo.raycastTarget = false;

        textoTiempo = AsegurarTexto(contenedor.transform, "TextoTiempo");
        RectTransform textoRect = textoTiempo.rectTransform;
        textoRect.anchorMin = new Vector2(0.78f, 0f);
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = Vector2.zero;
        textoRect.offsetMax = new Vector2(-6f, 0f);
        textoTiempo.text = "--";
        textoTiempo.fontSize = 14;
        textoTiempo.enableAutoSizing = true;
        textoTiempo.fontSizeMin = 12;
        textoTiempo.fontSizeMax = 14;
        textoTiempo.alignment = TextAlignmentOptions.Center;
        textoTiempo.color = new Color(0.10f, 0.22f, 0.42f, 1f);
        textoTiempo.fontStyle = FontStyles.Bold;
        textoTiempo.raycastTarget = false;

        contenedor.transform.SetAsLastSibling();
    }

    private static Image AsegurarImagen(Transform parent, string nombre)
    {
        Transform existente = parent.Find(nombre);
        GameObject objeto = existente != null
            ? existente.gameObject
            : new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));

        if (existente == null)
        {
            objeto.transform.SetParent(parent, false);
        }

        Image imagen = objeto.GetComponent<Image>();
        if (imagen.sprite == null)
        {
            imagen.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
        }

        return imagen;
    }

    private static TextMeshProUGUI AsegurarTexto(Transform parent, string nombre)
    {
        Transform existente = parent.Find(nombre);
        GameObject objeto = existente != null
            ? existente.gameObject
            : new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));

        if (existente == null)
        {
            objeto.transform.SetParent(parent, false);
        }

        TextMeshProUGUI texto = objeto.GetComponent<TextMeshProUGUI>();
        if (texto.font == null)
        {
            texto.font = TMP_Settings.defaultFontAsset;
        }

        return texto;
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
}
