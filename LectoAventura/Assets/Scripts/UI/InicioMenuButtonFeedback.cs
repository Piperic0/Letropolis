using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InicioMenuButtonFeedback : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerClickHandler
{
    private Image imagen;
    private AudioClip hoverClip;
    private AudioClip clickClip;
    private AudioClip confirmClip;
    private float hoverScale = 1.045f;
    private float pressedScale = 0.965f;
    private float animationSpeed = 14f;
    private Vector3 escalaObjetivo = Vector3.one;
    private Color colorBase;
    private AudioSource audioSource;
    private bool configurado;

    public void Configurar(
        Image targetImagen,
        TextMeshProUGUI texto,
        AudioClip hover,
        AudioClip click,
        AudioClip confirm,
        float escHover,
        float escPresionado,
        float velocidad)
    {
        imagen = targetImagen;
        hoverClip = hover;
        clickClip = click;
        confirmClip = confirm;
        hoverScale = escHover;
        pressedScale = escPresionado;
        animationSpeed = velocidad;

        escalaObjetivo = Vector3.one;
        transform.localScale = Vector3.one;

        if (imagen != null)
        {
            colorBase = imagen.color;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.85f;

        configurado = true;
    }

    private void Update()
    {
        if (!configurado)
        {
            return;
        }

        transform.localScale = Application.isPlaying
            ? Vector3.Lerp(transform.localScale, escalaObjetivo, Time.unscaledDeltaTime * animationSpeed)
            : Vector3.one;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        escalaObjetivo = Vector3.one * hoverScale;
        AjustarBrillo(1.08f);
        Reproducir(hoverClip, 0.65f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        escalaObjetivo = Vector3.one;
        AjustarBrillo(1f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        escalaObjetivo = Vector3.one * pressedScale;
        AjustarBrillo(0.93f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        escalaObjetivo = Vector3.one * hoverScale;
        AjustarBrillo(1.08f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Reproducir(clickClip, 0.85f);
    }

    private void AjustarBrillo(float factor)
    {
        if (imagen == null)
        {
            return;
        }

        imagen.color = new Color(
            Mathf.Clamp01(colorBase.r * factor),
            Mathf.Clamp01(colorBase.g * factor),
            Mathf.Clamp01(colorBase.b * factor),
            colorBase.a);
    }

    private void Reproducir(AudioClip clip, float volumen)
    {
        if (!Application.isPlaying || clip == null || audioSource == null)
        {
            return;
        }

        audioSource.PlayOneShot(clip, volumen);
    }
}
