using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDesOnLoad : MonoBehaviour
{
    private void Awake()
    {
            DontDestroyOnLoad(gameObject);   
    }
}
