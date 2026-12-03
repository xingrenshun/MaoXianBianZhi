using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class ImageFillAndFade : MonoBehaviour
{
    public Image targetImage;
    public float fillDuration = 1f;
    public float fadeDuration = 1f;
    public float startAlpha = 0.2f;

    private void OnEnable()
    {

        StartCoroutine(addingdelay());
    }


    IEnumerator addingdelay()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        if (targetImage == null)
        {
            Debug.LogError("Image reference is missing!");
            yield break;
        }

        // Set initial states
        targetImage.fillAmount = 0f;

        Color startColor = targetImage.color;
        startColor.a = startAlpha;
        targetImage.color = startColor;

        // Animate fill
        targetImage.DOFillAmount(1f, fillDuration).SetEase(Ease.Linear).SetUpdate(true);

        // Animate fade
        targetImage.DOFade(1f, fadeDuration).SetEase(Ease.InOutSine).SetUpdate(true);

    }
}
