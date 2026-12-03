using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnotFillingShader : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private float revealDuration = 2f;

    private float fillValue = 0f;
    private Material mat;
    private bool isRevealing = false;

    private void Awake()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        mat = targetRenderer.material;
        mat.SetFloat("_Fill", 0f); // start invisible
        
    }
    //void Start()
    //{
    //}

    void Update()
    {
        if (isRevealing)
        {
            fillValue += Time.deltaTime / revealDuration;
            mat.SetFloat("_Fill", Mathf.Clamp01(fillValue));

            if (fillValue >= 1f)
            {
                isRevealing = false; // stop when fully visible
               
            }
        }
    }

    public void StartReveal()
    {
        Awake();

        fillValue = 0f;
        //mat.SetFloat("_Fill", 0f);
        isRevealing = true;
    }

    public void resetdata()
    {
        mat = targetRenderer.material;
        mat.SetFloat("_Fill", 0f); // start invisible
    }
}