using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransitionManager : MonoBehaviour
{
    private static SceneTransitionManager instance;

    [SerializeField] private float fadeOutDuration = 0.28f;
    [SerializeField] private float fadeInDuration = 0.26f;
    [SerializeField] private Color fadeColor = new Color(0f, 0f, 0f, 1f);

    private CanvasGroup fadeGroup;
    private Image fadeImage;
    private bool isTransitioning;

    public static bool HasInstance => instance != null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        EnsureInstance();
    }

    public static void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("No se pudo cargar la escena porque el nombre esta vacio.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"No se pudo cargar la escena '{sceneName}'. Verifica que exista y este agregada al Build Settings.");
            return;
        }

        EnsureInstance().IniciarTransicion(sceneName);
    }

    private static SceneTransitionManager EnsureInstance()
    {
        if (instance != null)
        {
            return instance;
        }

        GameObject go = new GameObject("SceneTransitionManager");
        instance = go.AddComponent<SceneTransitionManager>();
        DontDestroyOnLoad(go);
        return instance;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        CrearOverlay();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CrearOverlay();
        StopAllCoroutines();
        StartCoroutine(FadeCanvas(0f, fadeInDuration));
        isTransitioning = false;
    }

    private void IniciarTransicion(string sceneName)
    {
        if (isTransitioning)
        {
            return;
        }

        StartCoroutine(Transicionar(sceneName));
    }

    private IEnumerator Transicionar(string sceneName)
    {
        isTransitioning = true;
        CrearOverlay();
        yield return FadeCanvas(1f, fadeOutDuration);
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeCanvas(float targetAlpha, float duration)
    {
        if (fadeGroup == null)
        {
            yield break;
        }

        float start = fadeGroup.alpha;
        float elapsed = 0f;
        duration = Mathf.Max(0.01f, duration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(start, targetAlpha, elapsed / duration);
            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
        fadeGroup.blocksRaycasts = targetAlpha > 0.01f;
    }

    private void CrearOverlay()
    {
        if (fadeGroup != null && fadeImage != null)
        {
            fadeImage.color = fadeColor;
            return;
        }

        Canvas canvas = GetComponentInChildren<Canvas>(true);
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("FadeCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        GameObject fadeObject = new GameObject("FadeImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        fadeObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = fadeObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        fadeImage = fadeObject.GetComponent<Image>();
        fadeImage.color = fadeColor;
        fadeImage.raycastTarget = false;

        fadeGroup = fadeObject.GetComponent<CanvasGroup>();
        fadeGroup.alpha = 1f;
        fadeGroup.blocksRaycasts = true;
        fadeGroup.interactable = false;
    }
}
