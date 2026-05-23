using UnityEngine;

public static class ProgresoJuego
{
    public const string AciertosKey = "Aciertos";
    public const string ErroresKey = "Errores";
    public const string TotalPreguntasKey = "TotalPreguntas";
    public const string PreguntasConApoyoKey = "PreguntasConApoyo";
    public const string UltimoModuloSceneKey = "UltimoModuloScene";
    public const string UltimoModuloNombreKey = "UltimoModuloNombre";
    public const string NivelActualKey = "NivelActual";
    public const string RachaAciertosKey = "RachaAciertos";
    public const string RachaErroresKey = "RachaErrores";
    public const string TiempoTotalMsKey = "TiempoTotalMs";
    public const string CambioNivelKey = "UltimoCambioNivel";

    public const int NivelMinimo = 1;
    public const int NivelMaximo = 3;
    public const int TotalPreguntasDemo = 5;
    public const int AciertosParaSubirNivel = 3;
    public const int ErroresParaBajarNivel = 2;

    public static int NivelActual => Mathf.Clamp(PlayerPrefs.GetInt(NivelActualKey, NivelMinimo), NivelMinimo, NivelMaximo);
    public static int RachaAciertos => PlayerPrefs.GetInt(RachaAciertosKey, 0);
    public static int RachaErrores => PlayerPrefs.GetInt(RachaErroresKey, 0);

    public static string RegistrarRespuesta(bool correcta, float tiempoRespuesta)
    {
        bool esTimeout = tiempoRespuesta <= 0f;
        if (esTimeout)
        {
            correcta = false;
        }

        int nivel = NivelActual;
        int rachaAciertos = RachaAciertos;
        int rachaErrores = RachaErrores;
        string cambioNivel = "mantiene";

        if (correcta)
        {
            rachaAciertos++;
            rachaErrores = 0;

            if (rachaAciertos >= AciertosParaSubirNivel && nivel < NivelMaximo)
            {
                nivel++;
                rachaAciertos = 0;
                cambioNivel = "sube";
            }
        }
        else
        {
            rachaErrores++;
            rachaAciertos = 0;

            if (rachaErrores >= ErroresParaBajarNivel && nivel > NivelMinimo)
            {
                nivel--;
                rachaErrores = 0;
                cambioNivel = "baja";
            }
        }

        int tiempoMs = esTimeout
            ? 0
            : Mathf.RoundToInt(tiempoRespuesta * 1000f);

        PlayerPrefs.SetInt(NivelActualKey, nivel);
        PlayerPrefs.SetInt(RachaAciertosKey, rachaAciertos);
        PlayerPrefs.SetInt(RachaErroresKey, rachaErrores);
        PlayerPrefs.SetInt(TiempoTotalMsKey, PlayerPrefs.GetInt(TiempoTotalMsKey, 0) + tiempoMs);
        PlayerPrefs.SetString(CambioNivelKey, cambioNivel);
        PlayerPrefs.Save();

        return cambioNivel;
    }

    public static void GuardarResultadoModulo(int aciertos, int errores, int totalPreguntas, int preguntasConApoyo, string escenaModulo, string nombreModulo)
    {
        PlayerPrefs.SetInt(AciertosKey, aciertos);
        PlayerPrefs.SetInt(ErroresKey, errores);
        PlayerPrefs.SetInt(TotalPreguntasKey, totalPreguntas);
        PlayerPrefs.SetInt(PreguntasConApoyoKey, preguntasConApoyo);
        PlayerPrefs.SetString(UltimoModuloSceneKey, escenaModulo);
        PlayerPrefs.SetString(UltimoModuloNombreKey, nombreModulo);
        PlayerPrefs.Save();
    }

    public static float ObtenerTiempoLimitePorNivel()
    {
        int nivel = NivelActual;
        switch (nivel)
        {
            case 1:
                return 14f;
            case 2:
                return 11f;
            case 3:
                return 8f;
            default:
                return 14f;
        }
    }

    public static string ObtenerNombreNivel()
    {
        switch (NivelActual)
        {
            case 1:
                return "Facil";
            case 2:
                return "Medio";
            default:
                return "Dificil";
        }
    }

    public static string ObtenerResumenAdaptativo()
    {
        return $"Regla adaptativa: {AciertosParaSubirNivel} aciertos seguidos suben el nivel y {ErroresParaBajarNivel} errores seguidos lo bajan.";
    }

    public static void ReiniciarSesion()
    {
        PlayerPrefs.SetInt(AciertosKey, 0);
        PlayerPrefs.SetInt(ErroresKey, 0);
        PlayerPrefs.SetInt(TotalPreguntasKey, 0);
        PlayerPrefs.SetInt(PreguntasConApoyoKey, 0);
        PlayerPrefs.SetInt(NivelActualKey, NivelMinimo);
        PlayerPrefs.SetInt(RachaAciertosKey, 0);
        PlayerPrefs.SetInt(RachaErroresKey, 0);
        PlayerPrefs.SetInt(TiempoTotalMsKey, 0);
        PlayerPrefs.SetString(CambioNivelKey, "mantiene");
        PlayerPrefs.Save();
    }
}
