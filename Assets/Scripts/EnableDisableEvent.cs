using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnableDisableEvent : MonoBehaviour
{
    public UnityEvent onenableevt, ondisableevt;

    public float delayforcalling=0;

    private void OnEnable()
    {
        StartCoroutine(delaycallenable());
    }
    private void OnDisable()
    {
        StartCoroutine(delaycalldisable());

    }

    IEnumerator delaycallenable()
    {


        yield return new WaitForSeconds(delayforcalling);
        if (onenableevt != null)
        {
            onenableevt?.Invoke();
        }
    }


    IEnumerator delaycalldisable()
    {

        yield return new WaitForSeconds(delayforcalling);
        if (ondisableevt != null)
        {
            ondisableevt?.Invoke();
        }
    }

}
