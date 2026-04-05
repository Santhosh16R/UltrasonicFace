using UnityEngine;
using DG.Tweening;

public class UiToggle : MonoBehaviour
{
    public RectTransform target; // The element to animate
    private bool _isToggled = false;

    [Header("Animation Settings")]
    public Vector2 posA;
    public Vector2 posB;
    public float duration = 0.4f;
    public Ease animationEase = Ease.InOutQuad;

    public void ToggleAnimation()
    {
        // Flip the state
        _isToggled = !_isToggled;

        // Choose destination based on state
        Vector2 destination = _isToggled ? posB : posA;

        // Execute Tween
        target.DOAnchorPos(destination, duration).SetEase(animationEase);

        // Optional: Add a subtle scale "pop" for tablet feedback
        target.DOPunchScale(Vector3.one * 0.05f, 0.2f);
    }
}