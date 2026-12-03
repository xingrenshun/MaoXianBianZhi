using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UITearDropAnimator : MonoBehaviour
{
    public RectTransform startPoint; // Eye position
    public Vector2 dropOffset = new Vector2(0f, -150f);
    public float fallDuration = 1f;
    public float fadeDuration = 0.5f;
    public float scaleStretch = 1.2f;
    public float scaleDuration = 0.2f;
    public float delayBetweenTears = 0.5f;
    public Image tearImage;

    private RectTransform rt;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        if (tearImage == null) tearImage = GetComponent<Image>();
    }

    void OnEnable()
    {
        StartTearLoop();
    }

    void StartTearLoop()
    {
        DOTween.Kill(rt); // Kill previous tweens on this object

        Sequence seq = DOTween.Sequence().SetLoops(-1, LoopType.Restart);

        seq.AppendCallback(() =>
        {
            ResetTear(); // Fully reset
        });

        // Scale from 0 to stretch
        seq.Append(rt.DOScale(new Vector3(0.4f, scaleStretch, 1f), scaleDuration).SetEase(Ease.OutBack));

        // Fall + fade
        seq.Append(rt.DOAnchorPos(rt.anchoredPosition + dropOffset, fallDuration).SetEase(Ease.InQuad));
        seq.Join(tearImage.DOFade(0f, fadeDuration).SetEase(Ease.InSine));

        // Optional wait before looping
        seq.AppendInterval(delayBetweenTears);
    }

    void ResetTear()
    {
        rt.anchoredPosition = startPoint.anchoredPosition;
        rt.localScale = Vector3.zero;

        var color = tearImage.color;
        color.a = 1f;
        tearImage.color = color;
    }
}
