using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class WaterTimeDriverUI : MonoBehaviour
{
    private Material material;

    void Start()
    {
        material = new Material(GetComponent<Image>().material);
        GetComponent<Image>().material = material;
    }

    void Update()
    {
        material.SetFloat("_UnscaledTime", Time.unscaledTime);
    }
}
