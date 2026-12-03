using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HappyAnim : Singleton<HappyAnim>
{
    public GameObject HappyCharacter;
    public GameObject SadCharacter;


    public void PlayHappyAnimFor2Sec()
    {
        StartCoroutine(waitforsec());
    }


    IEnumerator waitforsec()
    {
        HappyCharacter.SetActive(true);
        SadCharacter.SetActive(false);
        yield return new WaitForSeconds(3f);

        HappyCharacter.SetActive(false);
        SadCharacter.SetActive(true);
    }


}
