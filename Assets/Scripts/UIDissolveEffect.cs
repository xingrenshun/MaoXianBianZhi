using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIDissolveEffect : MonoBehaviour
{
    [Header("UI Settings")]
    public Image targetImage;
    public Material dissolveMaterial;  // assign your dissolve shader material
    public float dissolveDuration = 1.5f;

    private Material runtimeMat;

    void OnEnable()
    {
        // Auto-play dissolve when the object is enabled
        PlayDissolveIn();
    }

    public void PlayDissolveIn()
    {
        PlayDissolve(false); // false = appear
    }

    public void PlayDissolveOut()
    {
        PlayDissolve(true); // true = disappear
    }

    private void PlayDissolve(bool dissolveOut)
    {
        if (targetImage == null) targetImage = GetComponent<Image>();

        // Clone material so only this Image uses it
        runtimeMat = new Material(dissolveMaterial);
        targetImage.material = runtimeMat;

        StopAllCoroutines();
        StartCoroutine(RunDissolve(dissolveOut));
    }

    private IEnumerator RunDissolve(bool dissolveOut)
    {
        float t = 0f;

        // Fix: shader expects 1 → 0 for appear, 0 → 1 for disappear
        float start = dissolveOut ? 0f : 1f;
        float end = dissolveOut ? 1f : 0f;

        runtimeMat.SetFloat("_Threshold", start);
        ForceUIRedraw();

        while (t < dissolveDuration)
        {
            t += Time.deltaTime;
            float v = Mathf.Lerp(start, end, t / dissolveDuration);

            runtimeMat.SetFloat("_Threshold", v);
            ForceUIRedraw();
            yield return null;
        }

        runtimeMat.SetFloat("_Threshold", end);
        ForceUIRedraw();
    }

    private void ForceUIRedraw()
    {
        // These calls ensure Unity UI repaints
        targetImage.material = runtimeMat;
        targetImage.SetMaterialDirty();
        targetImage.SetVerticesDirty();
    }
}
