using UnityEngine;
using DG.Tweening;

public abstract class PanelController : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public RectTransform rectTransform;

    public virtual void Show()
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, 0.3f);
        rectTransform.DOAnchorPos(Vector2.zero, 0.3f).SetEase(Ease.OutBack);
    }

    public virtual void Hide()
    {
        canvasGroup.DOFade(0, 0.2f);
        rectTransform.DOAnchorPos(new Vector2(0, -50), 0.2f).OnComplete(() => {
            gameObject.SetActive(false);
        });
    }
}