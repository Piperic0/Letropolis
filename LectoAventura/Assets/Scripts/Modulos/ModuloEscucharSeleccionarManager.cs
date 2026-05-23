using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ModuloEscucharSeleccionarManager : MonoBehaviour
{
    private const int TotalPreguntasActividad = ProgresoJuego.TotalPreguntasDemo;
    private const string NombreEscena = "ModuloEscucharSeleccionar";
    private const string NombreModulo = "Modulo Escuchar";
    private const string RutaAudioLetras = "Audio/Letras/";
    private const string NombreFondoVisual = "ImagenFondoModuloEscuchar";
    private const string RutaFondoModulo = "Imagenes/Actividades/modulo_escuchar_usuario";
    private const string RutaBotonPrincipal = "Imagenes/Actividades/modulo_escuchar_boton_principal";
    private const string RutaBotonOpcion = "Imagenes/Actividades/modulo_escuchar_boton_opcion";
    private const string RutaBotonAviso = "Imagenes/Actividades/modulo_escuchar_boton_aviso";
    private const string RutaBotonVolver = "Imagenes/Actividades/modulo_escuchar_boton_volver";
    private const int ErroresParaMostrarPista = 2;
    private const float DelayAvance = 1.15f;

    [System.Serializable]
    public class PreguntaAuditiva
    {
        public string referenciaSonora;
        public AudioClip audioClip;
        public string opcionA;
        public string opcionB;
        public string correcta;
        public string pista;
    }

    [SerializeField] private PreguntaAuditiva[] preguntasPersonalizadas;

    private PreguntaAuditiva[] preguntas;
    private int indicePregunta;
    private int aciertos;
    private int errores;
    private int erroresEnPregunta;
    private int preguntasConApoyo;
    private float inicioPregunta;
    private bool primerIntentoEnPregunta;
    private bool audioYaReproducido;
    private Coroutine avancePendiente;

    private AudioSource audioSource;
    private Button botonPlay;
    private Button botonPausa;
    private Button botonRepetir;
    private Button botonOpcionA;
    private Button botonOpcionB;
    private Button botonReiniciar;
    private Button botonVolverMenu;
    private Image panelRetroalimentacion;
    private TextMeshProUGUI textoConsigna;
    private TextMeshProUGUI textoRetroalimentacion;
    private TextMeshProUGUI textoBotonPlay;
    private TextMeshProUGUI textoBotonPausa;
    private TextMeshProUGUI textoBotonRepetir;
    private TextMeshProUGUI textoBotonA;
    private TextMeshProUGUI textoBotonB;
    private TextMeshProUGUI textoBotonReiniciar;
    private TextMeshProUGUI textoBotonVolver;

    void Start()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        ConstruirInterfaz();
        InicializarAudio();
        InicializarPreguntas();
        MostrarPregunta();
    }

    private void OnEnable()
    {
    }

    private void OnValidate()
    {
    }

    private void InicializarAudio()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.volume = 1f;
    }

    private void ConstruirInterfaz()
    {
        CrearEventSystemSiHaceFalta();

        Canvas canvas = CrearCanvas();
        Camera camara = Camera.main;
        TMP_FontAsset fuente = TMP_Settings.defaultFontAsset;

        if (camara != null)
        {
            ActividadTemaVisual.AplicarFondoDesdeRuta(canvas, camara, NombreFondoVisual, RutaFondoModulo, new Color(0.18f, 0.52f, 0.84f, 1f));
        }

        TextMeshProUGUI titulo = CrearTexto(canvas.transform, "TituloModuloEscuchar", string.Empty, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -60), new Vector2(900, 80), 36, fuente);
        titulo.color = new Color(1f, 1f, 1f, 0f);

        textoConsigna = CrearTexto(canvas.transform, "TextoConsigna", "Escucha y selecciona la opcion correcta\nPregunta 1 de 4", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -220), new Vector2(920, 90), 30, fuente);

        OcultarBotonAntiguo(canvas.transform, "BotonEscuchar");

        botonPlay = CrearBoton(canvas.transform, "BotonPlayAudio", new Vector2(-170, -35), new Vector2(180, 76), "Play", fuente, out textoBotonPlay);
        botonPlay.onClick.RemoveAllListeners();
        botonPlay.onClick.AddListener(ReproducirAudioActual);

        botonPausa = CrearBoton(canvas.transform, "BotonPausaAudio", new Vector2(0, -35), new Vector2(180, 76), "Pausa", fuente, out textoBotonPausa);
        botonPausa.onClick.RemoveAllListeners();
        botonPausa.onClick.AddListener(PausarAudioActual);

        botonRepetir = CrearBoton(canvas.transform, "BotonRepetirAudio", new Vector2(170, -35), new Vector2(180, 76), "Repetir", fuente, out textoBotonRepetir);
        botonRepetir.onClick.RemoveAllListeners();
        botonRepetir.onClick.AddListener(RepetirAudioActual);

        botonOpcionA = CrearBoton(canvas.transform, "BotonOpcionA", new Vector2(-170, -155), new Vector2(240, 90), "A", fuente, out textoBotonA);
        botonOpcionA.onClick.RemoveAllListeners();
        botonOpcionA.onClick.AddListener(() => ValidarRespuesta(textoBotonA.text));

        botonOpcionB = CrearBoton(canvas.transform, "BotonOpcionB", new Vector2(170, -155), new Vector2(240, 90), "B", fuente, out textoBotonB);
        botonOpcionB.onClick.RemoveAllListeners();
        botonOpcionB.onClick.AddListener(() => ValidarRespuesta(textoBotonB.text));

        panelRetroalimentacion = CrearPanel(canvas.transform, "PanelRetroalimentacion");
        textoRetroalimentacion = CrearTexto(canvas.transform, "TextoRetroalimentacion", "Vista previa del modulo en el editor.", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -570), new Vector2(360, 42), 18, fuente);

        botonReiniciar = CrearBoton(canvas.transform, "BotonReiniciar", new Vector2(-158, -340), new Vector2(260, 70), "Reiniciar", fuente, out textoBotonReiniciar);
        botonReiniciar.onClick.RemoveAllListeners();
        botonReiniciar.onClick.AddListener(ReiniciarActividad);

        botonVolverMenu = CrearBoton(canvas.transform, "BotonVolverMenu", new Vector2(158, -340), new Vector2(260, 70), "Volver", fuente, out textoBotonVolver);
        botonVolverMenu.onClick.RemoveAllListeners();
        botonVolverMenu.onClick.AddListener(() => CargarEscena("MenuPrincipal"));

        AplicarTemaVisual();
    }

    private void InicializarPreguntas()
    {
        preguntas = preguntasPersonalizadas != null && preguntasPersonalizadas.Length > 0
            ? preguntasPersonalizadas
            : CrearPreguntasPorNivel();

        foreach (PreguntaAuditiva pregunta in preguntas)
        {
            if (pregunta.audioClip != null || string.IsNullOrWhiteSpace(pregunta.referenciaSonora))
            {
                continue;
            }

            pregunta.audioClip = Resources.Load<AudioClip>(RutaAudioLetras + pregunta.referenciaSonora);
            if (pregunta.audioClip == null)
            {
                Debug.LogWarning($"[ModuloEscuchar] Audio no encontrado: {RutaAudioLetras}{pregunta.referenciaSonora}");
            }
        }
    }

    private PreguntaAuditiva[] CrearPreguntasPorNivel()
    {
        return new PreguntaAuditiva[]
        {
            new PreguntaAuditiva { referenciaSonora = "b", opcionA = "b", opcionB = "d", correcta = "b", pista = "Empieza con una barriga hacia adelante." },
            new PreguntaAuditiva { referenciaSonora = "d", opcionA = "d", opcionB = "b", correcta = "d", pista = "Empieza con una barriga hacia atras." },
            new PreguntaAuditiva { referenciaSonora = "p", opcionA = "p", opcionB = "q", correcta = "p", pista = "Su palito cuelga hacia abajo y a la izquierda." },
            new PreguntaAuditiva { referenciaSonora = "q", opcionA = "q", opcionB = "p", correcta = "q", pista = "Su palito cuelga hacia abajo y a la derecha." },
            new PreguntaAuditiva { referenciaSonora = "ba", opcionA = "ba", opcionB = "da", correcta = "ba", pista = "Escucha el sonido suave al inicio." },
            new PreguntaAuditiva { referenciaSonora = "da", opcionA = "da", opcionB = "ba", correcta = "da", pista = "Escucha el sonido mas fuerte al inicio." },
            new PreguntaAuditiva { referenciaSonora = "pa", opcionA = "pa", opcionB = "que", correcta = "pa", pista = "Suena como el inicio de papa." },
            new PreguntaAuditiva { referenciaSonora = "que", opcionA = "que", opcionB = "pe", correcta = "que", pista = "Suena como el inicio de queso." },
            new PreguntaAuditiva { referenciaSonora = "boca", opcionA = "boca", opcionB = "dedo", correcta = "boca", pista = "Es lo que usas para hablar y comer." },
            new PreguntaAuditiva { referenciaSonora = "dedo", opcionA = "dedo", opcionB = "boca", correcta = "dedo", pista = "Lo usas para senalar cosas." },
            new PreguntaAuditiva { referenciaSonora = "pato", opcionA = "pato", opcionB = "queso", correcta = "pato", pista = "Es un animal que nada y dice cuac." },
            new PreguntaAuditiva { referenciaSonora = "queso", opcionA = "queso", opcionB = "pato", correcta = "queso", pista = "Es un alimento blanco que va en la pizza." }
        };
    }

    private void MostrarPregunta()
    {
        if (avancePendiente != null)
        {
            StopCoroutine(avancePendiente);
            avancePendiente = null;
        }

        if (preguntas == null || preguntas.Length == 0)
        {
            return;
        }

        if (indicePregunta >= TotalPreguntasActividad)
        {
            GuardarResultados();
            CargarEscena("FinActividad");
            return;
        }

        primerIntentoEnPregunta = true;
        audioYaReproducido = false;
        erroresEnPregunta = 0;
        PreguntaAuditiva preguntaActual = ObtenerPreguntaActual();
        textoConsigna.text =
            $"<b>Nivel {ProgresoJuego.NivelActual}</b> - Pregunta {indicePregunta + 1} de {TotalPreguntasActividad}\n" +
            "<size=90%>Escucha y elige la opcion correcta</size>";
        textoBotonA.text = preguntaActual.opcionA.ToUpperInvariant();
        textoBotonB.text = preguntaActual.opcionB.ToUpperInvariant();
        textoRetroalimentacion.text = "Presiona Play, escucha y elige.";
        textoRetroalimentacion.color = Color.white;
        RestablecerColoresBotonesRespuesta();
        inicioPregunta = Time.unscaledTime;

        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.clip = preguntaActual.audioClip;
        }

        CambiarEstadoBotonesRespuesta(false);
        CambiarEstadoBotonesAudio(true);
    }

    private void MostrarVistaPreviaEditor()
    {
        if (preguntas == null || preguntas.Length == 0)
        {
            return;
        }

        indicePregunta = 0;

        PreguntaAuditiva preguntaActual = preguntas[0];
        textoConsigna.text = "Nivel 1 - Escucha y selecciona\nPregunta 1 de 5";
        textoBotonA.text = preguntaActual.opcionA;
        textoBotonB.text = preguntaActual.opcionB;
        textoRetroalimentacion.text = "Vista previa del modulo en el editor.";
        textoRetroalimentacion.color = Color.white;
        erroresEnPregunta = 0;
        audioYaReproducido = false;
        RestablecerColoresBotonesRespuesta();

        CambiarEstadoBotonesRespuesta(false);
        CambiarEstadoBotonesAudio(true);
    }

    private void AplicarTemaVisual()
    {
        ConfigurarTextoConsigna();
        ConfigurarBotonTematico(botonPlay, textoBotonPlay, RutaBotonPrincipal, new Vector2(-190f, -360f), new Vector2(168f, 58f), 18, new Color(0.10f, 0.28f, 0.10f, 1f), new Color(0.70f, 0.88f, 0.58f, 1f), new Color(0.28f, 0.53f, 0.20f, 1f));
        ConfigurarBotonTematico(botonPausa, textoBotonPausa, RutaBotonPrincipal, new Vector2(0f, -360f), new Vector2(168f, 58f), 18, new Color(0.34f, 0.17f, 0.04f, 1f), new Color(1f, 0.78f, 0.52f, 1f), new Color(0.70f, 0.44f, 0.18f, 1f));
        ConfigurarBotonTematico(botonRepetir, textoBotonRepetir, RutaBotonPrincipal, new Vector2(190f, -360f), new Vector2(168f, 58f), 18, new Color(0.07f, 0.22f, 0.34f, 1f), new Color(0.58f, 0.82f, 0.92f, 1f), new Color(0.24f, 0.50f, 0.66f, 1f));
        ConfigurarBotonTematico(botonOpcionA, textoBotonA, RutaBotonOpcion, new Vector2(-128f, -470f), new Vector2(214f, 62f), 26, new Color(0.24f, 0.13f, 0.02f, 1f), new Color(1f, 0.82f, 0.46f, 1f), new Color(0.72f, 0.48f, 0.16f, 1f));
        ConfigurarBotonTematico(botonOpcionB, textoBotonB, RutaBotonOpcion, new Vector2(128f, -470f), new Vector2(214f, 62f), 26, new Color(0.07f, 0.22f, 0.34f, 1f), new Color(0.58f, 0.82f, 0.92f, 1f), new Color(0.24f, 0.50f, 0.66f, 1f));
        ConfigurarAviso();
        ConfigurarBotonTematico(botonReiniciar, textoBotonReiniciar, RutaBotonPrincipal, new Vector2(-145f, -660f), new Vector2(220f, 54f), 17, new Color(0.10f, 0.28f, 0.10f, 1f), new Color(0.70f, 0.88f, 0.58f, 1f), new Color(0.28f, 0.53f, 0.20f, 1f));
        ConfigurarBotonTematico(botonVolverMenu, textoBotonVolver, RutaBotonVolver, new Vector2(145f, -660f), new Vector2(220f, 54f), 17, new Color(0.20f, 0.10f, 0.34f, 1f), new Color(0.78f, 0.68f, 0.92f, 1f), new Color(0.44f, 0.30f, 0.62f, 1f));
    }

    private void ConfigurarTextoConsigna()
    {
        if (textoConsigna == null)
        {
            return;
        }

        RectTransform rect = textoConsigna.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, -300f);
        rect.sizeDelta = new Vector2(620f, 72f);

        textoConsigna.fontSize = 21;
        textoConsigna.enableAutoSizing = true;
        textoConsigna.fontSizeMin = 16;
        textoConsigna.fontSizeMax = 21;
        textoConsigna.alignment = TextAlignmentOptions.Center;
        textoConsigna.color = new Color(0.12f, 0.26f, 0.56f, 1f);
        textoConsigna.fontStyle = FontStyles.Bold;
    }

    private void ConfigurarAviso()
    {
        if (panelRetroalimentacion != null)
        {
            RectTransform rect = panelRetroalimentacion.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, -604f);
            rect.sizeDelta = new Vector2(430f, 54f);

            Texture2D textura = Resources.Load<Texture2D>(RutaBotonAviso);
            if (textura != null)
            {
                panelRetroalimentacion.sprite = CrearSprite(textura);
                panelRetroalimentacion.type = Image.Type.Simple;
                panelRetroalimentacion.color = Color.white;
            }
        }

        if (textoRetroalimentacion != null)
        {
            RectTransform textoRect = textoRetroalimentacion.rectTransform;
            textoRect.anchorMin = new Vector2(0.5f, 1f);
            textoRect.anchorMax = new Vector2(0.5f, 1f);
            textoRect.pivot = new Vector2(0.5f, 0.5f);
            textoRect.anchoredPosition = new Vector2(0f, -604f);
            textoRect.sizeDelta = new Vector2(390f, 44f);

            textoRetroalimentacion.fontSize = 15;
            textoRetroalimentacion.enableAutoSizing = true;
            textoRetroalimentacion.fontSizeMin = 12;
            textoRetroalimentacion.fontSizeMax = 15;
            textoRetroalimentacion.alignment = TextAlignmentOptions.Center;
            textoRetroalimentacion.fontStyle = FontStyles.Bold;
        }
    }

    private void ReproducirAudioActual()
    {
        if (preguntas == null || indicePregunta < 0 || indicePregunta >= preguntas.Length)
        {
            return;
        }

        PreguntaAuditiva preguntaActual = ObtenerPreguntaActual();

        if (preguntaActual.audioClip == null)
        {
            if (textoRetroalimentacion != null)
            {
                textoRetroalimentacion.text = $"Audio pendiente: '{preguntaActual.referenciaSonora}'. Puedes elegir mirando las opciones.";
                textoRetroalimentacion.color = new Color(1f, 0.94f, 0.6f);
            }
            audioYaReproducido = true;
            CambiarEstadoBotonesRespuesta(true);
            return;
        }

        if (audioSource != null)
        {
            if (audioSource.clip == preguntaActual.audioClip && audioSource.time > 0f && !audioSource.isPlaying)
            {
                audioSource.UnPause();
            }
            else
            {
                audioSource.Stop();
                audioSource.clip = preguntaActual.audioClip;
                audioSource.Play();
            }
        }

        if (textoRetroalimentacion != null)
        {
            textoRetroalimentacion.text = "Escucha con atencion y luego elige una opcion.";
            textoRetroalimentacion.color = Color.white;
        }

        audioYaReproducido = true;
        CambiarEstadoBotonesRespuesta(true);
    }

    private void PausarAudioActual()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }

        if (textoRetroalimentacion != null)
        {
            textoRetroalimentacion.text = "Audio en pausa. Presiona Play para continuar.";
            textoRetroalimentacion.color = Color.white;
        }
    }

    private void RepetirAudioActual()
    {
        if (preguntas == null || indicePregunta < 0 || indicePregunta >= preguntas.Length)
        {
            return;
        }

        PreguntaAuditiva preguntaActual = ObtenerPreguntaActual();
        if (preguntaActual.audioClip == null)
        {
            ReproducirAudioActual();
            return;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.clip = preguntaActual.audioClip;
            audioSource.Play();
        }

        if (textoRetroalimentacion != null)
        {
            textoRetroalimentacion.text = "Repite el sonido y elige la opcion correcta.";
            textoRetroalimentacion.color = Color.white;
        }

        audioYaReproducido = true;
        CambiarEstadoBotonesRespuesta(true);
    }

    private void ValidarRespuesta(string respuesta)
    {
        if (!audioYaReproducido)
        {
            if (textoRetroalimentacion != null)
            {
                textoRetroalimentacion.text = "Primero escucha el audio presionando Play.";
                textoRetroalimentacion.color = new Color(1f, 0.94f, 0.6f);
            }
            return;
        }

        if (preguntas == null || indicePregunta < 0 || indicePregunta >= preguntas.Length)
        {
            return;
        }

        PreguntaAuditiva preguntaActual = ObtenerPreguntaActual();
        bool esCorrecta = string.Equals(respuesta, preguntaActual.correcta, System.StringComparison.OrdinalIgnoreCase);
        float tiempoUsado = Time.unscaledTime - inicioPregunta;

        if (esCorrecta)
        {
            string cambioNivel = ProgresoJuego.RegistrarRespuesta(true, tiempoUsado);
            aciertos++;
            textoRetroalimentacion.text = CrearMensajeRetroalimentacion(true, cambioNivel, primerIntentoEnPregunta, erroresEnPregunta);
            textoRetroalimentacion.color = new Color(0.78f, 1f, 0.84f);
            CambiarEstadoInterfaz(false);
            indicePregunta++;
            if (avancePendiente != null)
            {
                StopCoroutine(avancePendiente);
            }

            avancePendiente = StartCoroutine(AvanzarTrasFeedback());
            return;
        }

        if (primerIntentoEnPregunta)
        {
            preguntasConApoyo++;
        }

        string cambio = ProgresoJuego.RegistrarRespuesta(false, tiempoUsado);
        errores++;
        erroresEnPregunta++;
        primerIntentoEnPregunta = false;
        textoRetroalimentacion.text = CrearMensajeRetroalimentacion(false, cambio, false, erroresEnPregunta);
        textoRetroalimentacion.color = new Color(1f, 0.92f, 0.66f);

        if (erroresEnPregunta >= ErroresParaMostrarPista)
        {
            ResaltarOpcionCorrecta(preguntaActual.correcta);
            MostrarPista(preguntaActual);
        }

        CambiarEstadoInterfaz(true);
    }

    private IEnumerator AvanzarTrasFeedback()
    {
        yield return new WaitForSecondsRealtime(DelayAvance);
        avancePendiente = null;

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        MostrarPregunta();
    }

    private void GuardarResultados()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        ProgresoJuego.GuardarResultadoModulo(aciertos, errores, TotalPreguntasActividad, preguntasConApoyo, NombreEscena, NombreModulo);
    }

    private void CambiarEstadoInterfaz(bool estado)
    {
        CambiarEstadoBotonesAudio(estado);
        CambiarEstadoBotonesRespuesta(estado);

        if (botonReiniciar != null)
        {
            botonReiniciar.interactable = true;
        }
    }

    private void CambiarEstadoBotonesAudio(bool estado)
    {
        if (botonPlay != null)
        {
            botonPlay.interactable = estado;
        }

        if (botonPausa != null)
        {
            botonPausa.interactable = estado;
        }

        if (botonRepetir != null)
        {
            botonRepetir.interactable = estado;
        }
    }

    private void CambiarEstadoBotonesRespuesta(bool estado)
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

    private void CargarEscena(string nombreEscena)
    {
        SceneTransitionManager.LoadScene(nombreEscena);
    }

    private PreguntaAuditiva ObtenerPreguntaActual()
    {
        int nivel = ProgresoJuego.NivelActual;
        int offset = (nivel - 1) * 4;
        int indice = offset + (indicePregunta % 4);
        indice = Mathf.Clamp(indice, 0, preguntas.Length - 1);
        return preguntas[indice];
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
            bool coincide = string.Equals(
                texto != null ? texto.text : string.Empty,
                correcta,
                System.StringComparison.OrdinalIgnoreCase);

            if (coincide)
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

    private void MostrarPista(PreguntaAuditiva pregunta)
    {
        if (pregunta == null || string.IsNullOrEmpty(pregunta.pista) || textoRetroalimentacion == null)
        {
            return;
        }

        textoRetroalimentacion.text = $"Pista: {pregunta.pista}\nVuelve a escuchar y elige con calma.";
        textoRetroalimentacion.color = new Color(1f, 0.94f, 0.6f);
    }

    private void RestablecerColoresBotonesRespuesta()
    {
        ConfigurarBotonTematico(
            botonOpcionA,
            textoBotonA,
            RutaBotonOpcion,
            new Vector2(-128f, -470f),
            new Vector2(214f, 62f),
            26,
            new Color(0.24f, 0.13f, 0.02f, 1f),
            new Color(1f, 0.82f, 0.46f, 1f),
            new Color(0.72f, 0.48f, 0.16f, 1f));

        ConfigurarBotonTematico(
            botonOpcionB,
            textoBotonB,
            RutaBotonOpcion,
            new Vector2(128f, -470f),
            new Vector2(214f, 62f),
            26,
            new Color(0.07f, 0.22f, 0.34f, 1f),
            new Color(0.58f, 0.82f, 0.92f, 1f),
            new Color(0.24f, 0.50f, 0.66f, 1f));
    }

    private static string CrearMensajeRetroalimentacion(bool correcta, string cambioNivel, bool primerIntento, int erroresActuales)
    {
        string mensaje = correcta
            ? primerIntento ? "Muy bien. Escuchaste correctamente." : "Bien. Lo lograste al intentarlo de nuevo."
            : erroresActuales <= 1
                ? "Casi. Escucha otra vez e intenta con calma."
                : "Intenta de nuevo. Puedes repetir el audio.";

        if (cambioNivel == "sube")
        {
            return $"{mensaje}\nSubiste de nivel.";
        }

        if (cambioNivel == "baja")
        {
            return $"{mensaje}\nBajamos un nivel para reforzar.";
        }

        return mensaje;
    }

    private void ReiniciarActividad()
    {
        if (avancePendiente != null)
        {
            StopCoroutine(avancePendiente);
            avancePendiente = null;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
        }

        indicePregunta = 0;
        aciertos = 0;
        errores = 0;
        erroresEnPregunta = 0;
        preguntasConApoyo = 0;
        audioYaReproducido = false;
        ProgresoJuego.ReiniciarSesion();
        MostrarPregunta();
    }

    private static void CrearEventSystemSiHaceFalta()
    {
        if (FindAnyObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }

    private static Canvas CrearCanvas()
    {
        Canvas canvasExistente = BuscarCanvasDeEscena();
        if (canvasExistente != null)
        {
            return canvasExistente;
        }

        GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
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

    private static TextMeshProUGUI CrearTexto(Transform parent, string nombre, string texto, Vector2 anchorMin, Vector2 anchorMax, Vector2 posicion, Vector2 tamano, float fuenteTamano, TMP_FontAsset fuente)
    {
        Transform existente = parent.Find(nombre);
        GameObject objetoTexto = existente != null
            ? existente.gameObject
            : new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));

        if (existente == null)
        {
            objetoTexto.transform.SetParent(parent, false);
        }

        RectTransform rect = objetoTexto.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        TextMeshProUGUI textoTMP = objetoTexto.GetComponent<TextMeshProUGUI>();
        textoTMP.font = fuente;
        textoTMP.text = texto;
        textoTMP.fontSize = fuenteTamano;
        textoTMP.alignment = TextAlignmentOptions.Center;
        textoTMP.color = Color.white;

        return textoTMP;
    }

    private static Button CrearBoton(Transform parent, string nombre, Vector2 posicion, Vector2 tamano, string texto, TMP_FontAsset fuente, out TextMeshProUGUI textoTMP)
    {
        Transform existente = parent.Find(nombre);
        GameObject botonObjeto = existente != null
            ? existente.gameObject
            : new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));

        if (existente == null)
        {
            botonObjeto.transform.SetParent(parent, false);
        }

        RectTransform rect = botonObjeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        Image imagen = botonObjeto.GetComponent<Image>();
        imagen.color = Color.white;
        imagen.type = Image.Type.Simple;

        Button boton = botonObjeto.GetComponent<Button>();
        ColorBlock colores = boton.colors;
        colores.normalColor = Color.white;
        colores.highlightedColor = new Color(0.96f, 0.96f, 0.96f, 1f);
        colores.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
        boton.colors = colores;

        textoTMP = CrearTexto(botonObjeto.transform, "Text", texto, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 32, fuente);
        textoTMP.color = new Color(0.2f, 0.2f, 0.2f, 1f);

        return boton;
    }

    private static void OcultarBotonAntiguo(Transform parent, string nombre)
    {
        Transform existente = parent.Find(nombre);
        if (existente != null)
        {
            existente.gameObject.SetActive(false);
        }
    }

    private static Image CrearPanel(Transform parent, string nombre)
    {
        Transform existente = parent.Find(nombre);
        GameObject panelObjeto = existente != null
            ? existente.gameObject
            : new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));

        if (existente == null)
        {
            panelObjeto.transform.SetParent(parent, false);
        }

        return panelObjeto.GetComponent<Image>();
    }

    private static void ConfigurarBotonTematico(
        Button boton,
        TextMeshProUGUI texto,
        string rutaSprite,
        Vector2 posicion,
        Vector2 tamano,
        int tamanioFuente,
        Color colorTexto,
        Color? colorBoton = null,
        Color? colorSombra = null)
    {
        if (boton == null)
        {
            return;
        }

        RectTransform rect = boton.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        Texture2D textura = Resources.Load<Texture2D>(rutaSprite);
        Sprite sprite = null;
        if (textura != null)
        {
            sprite = CrearSprite(textura);
        }

        if (texto == null)
        {
            Image imagenSinTexto = boton.GetComponent<Image>();
            if (imagenSinTexto != null && colorBoton.HasValue)
            {
                imagenSinTexto.color = colorBoton.Value;
            }

            ConfigurarColoresInteractivos(boton, colorBoton);
            LectoAventuraButtonStyle.Aplicar(boton, imagenSinTexto, null, sprite, colorSombra ?? new Color(0.08f, 0.28f, 0.58f, 1f));
            if (imagenSinTexto != null && colorBoton.HasValue)
            {
                imagenSinTexto.color = colorBoton.Value;
            }
            return;
        }

        RectTransform textoRect = texto.rectTransform;
        textoRect.anchorMin = Vector2.zero;
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = Vector2.zero;
        textoRect.offsetMax = Vector2.zero;
        texto.fontSize = tamanioFuente;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = Mathf.Max(16, tamanioFuente - 8);
        texto.fontSizeMax = tamanioFuente;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = colorTexto;
        texto.fontStyle = FontStyles.Bold;

        Image imagen = boton.GetComponent<Image>();
        if (imagen != null && colorBoton.HasValue)
        {
            imagen.color = colorBoton.Value;
        }

        ConfigurarColoresInteractivos(boton, colorBoton);
        LectoAventuraButtonStyle.Aplicar(boton, imagen, texto, sprite, colorSombra ?? new Color(0.08f, 0.28f, 0.58f, 1f));
        if (imagen != null && colorBoton.HasValue)
        {
            imagen.color = colorBoton.Value;
        }
    }

    private static void ConfigurarColoresInteractivos(Button boton, Color? colorBoton)
    {
        if (boton == null || !colorBoton.HasValue)
        {
            return;
        }

        Color baseColor = colorBoton.Value;
        ColorBlock colores = boton.colors;
        colores.normalColor = baseColor;
        colores.highlightedColor = AjustarBrillo(baseColor, 1.05f);
        colores.pressedColor = AjustarBrillo(baseColor, 0.92f);
        colores.selectedColor = baseColor;
        colores.disabledColor = new Color(baseColor.r, baseColor.g, baseColor.b, 0.78f);
        colores.colorMultiplier = 1f;
        colores.fadeDuration = 0.08f;
        boton.colors = colores;
    }

    private static Color AjustarBrillo(Color color, float factor)
    {
        return new Color(
            Mathf.Clamp01(color.r * factor),
            Mathf.Clamp01(color.g * factor),
            Mathf.Clamp01(color.b * factor),
            color.a);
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
