using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class LectoAventuraButtonStyle
{
    public static readonly Vector2 TamanoPrincipal = new Vector2(420f, 80f);
    public static readonly Vector2 TamanoEstandar = new Vector2(340f, 84f);

    public const float HoverScale = 1.045f;
    public const float PressedScale = 0.965f;
    public const float AnimationSpeed = 14f;

    public static void Aplicar(
        Button boton,
        Image imagen,
        TextMeshProUGUI texto,
        Sprite sprite,
        Color colorSombra,
        AudioClip hoverClip = null,
        AudioClip clickClip = null,
        AudioClip confirmClip = null,
        float hoverScale = HoverScale,
        float pressedScale = PressedScale,
        float animationSpeed = AnimationSpeed)
    {
        if (boton == null || imagen == null)
        {
            return;
        }

        if (sprite != null)
        {
            imagen.sprite = sprite;
            imagen.type = Image.Type.Simple;
            imagen.preserveAspect = false;
            imagen.raycastTarget = true;
        }

        Shadow sombra = boton.GetComponent<Shadow>();
        if (sombra == null)
        {
            sombra = boton.gameObject.AddComponent<Shadow>();
        }

        sombra.effectColor = new Color(colorSombra.r, colorSombra.g, colorSombra.b, 0.46f);
        sombra.effectDistance = new Vector2(0f, -7f);
        sombra.useGraphicAlpha = false;

        boton.transition = Selectable.Transition.None;

        InicioMenuButtonFeedback feedback = boton.GetComponent<InicioMenuButtonFeedback>();
        if (feedback == null)
        {
            feedback = boton.gameObject.AddComponent<InicioMenuButtonFeedback>();
        }

        feedback.Configurar(
            imagen,
            texto,
            hoverClip,
            clickClip,
            confirmClip,
            hoverScale,
            pressedScale,
            animationSpeed);
    }
}
