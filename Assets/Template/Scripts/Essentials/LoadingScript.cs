using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class LoadingScript : SingletonDoNotDestroy<LoadingScript>
{
    public Image loadingFill;
    public Text loadingProgress;
    public float addition, wait;
    public GameObject  loader;
    //public VideoPlayer videoplayer;

    public GameObject[] dots; // Assign 3 dots in Inspector
    public float dotInterval = 0.5f; // time between dots
    private Coroutine dotRoutine;


    public IEnumerator Start()
    {
        //appOpen.SetActive(true);
        loader.SetActive(true);

        //StartCoroutine(appOpenAuto());

        //yield return new WaitUntil(() => AdsHandler.appOpenNumber > 0);

        //yield return new WaitForSeconds(4);
        //if (AdsHandler.instance && AdsHandler.instance.appOpenAd != null)
        //{
        //    AdsHandler.instance.ShowAppOpenAd();
        //}

        //appOpen.SetActive(false);
        //loader.SetActive(true);
        //yield return new WaitUntil(()=> !AdsHandler.instance.isShowingAppOpenAd);

        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            StartCoroutine(AsynchronousLoad("ScrewGame"));
            dotRoutine = StartCoroutine(DotAnimation());
        }

        yield return null;
    }
    //IEnumerator appOpenAuto()
    //{
    //    yield return new WaitForSeconds(6);
    //    AdsHandler.appOpenNumber = 3;
    //}
    IEnumerator SetBanner()
    {
        Time.timeScale = 1;
        Time.timeScale = 1;
       
        Time.timeScale = 1;
        Time.timeScale = 1;
      
        yield return null;
    }
    public void LoadScene(string SceneName)
    {
        //UIInputBlocker.BlockNextClick();

        StartCoroutine(AsynchronousLoad(SceneName));
        dotRoutine = StartCoroutine(DotAnimation());

    }

    public IEnumerator AsynchronousLoad(string sceneName)
    {
        //if (sceneName != "MainMenu")
        //{
        //    if(MaxAdsManager.Instance)
        //        MaxAdsManager.Instance.isGameplayActive = true;
        //}
        //else
        //{
        //    if(MaxAdsManager.Instance)
        //        MaxAdsManager.Instance.isGameplayActive = false;

        //}
        //videoplayer.Play() ;
        //AdsHandler.instance.ShowBannerAds();
        Time.timeScale = 1;
        StartCoroutine(SetBanner());
        Time.timeScale = 1;
        GetComponent<CanvasGroup>().alpha = 1;
        GetComponent<CanvasGroup>().blocksRaycasts = true;
        int percentage = 0;
        AsyncOperation ao = SceneManager.LoadSceneAsync(sceneName);
        ao.allowSceneActivation = false;
        while (loadingFill.fillAmount < 1)
        {
            Time.timeScale = 1;
            percentage++;
            if (percentage < 101)
                loadingProgress.text = percentage + " %";
            loadingFill.fillAmount += addition;
            yield return new WaitForSeconds(wait);
        }

        Time.timeScale = 1;
        yield return new WaitUntil(() => ao.progress >= 0.9f);

        Time.timeScale = 1;
        ao.allowSceneActivation = true;

        Time.timeScale = 1;
        if (sceneName == "ScrewGame")
        {

        }
        else
        {
            Invoke(nameof(Test), 0.4f);

        }
    }
    public void Test()
    {
        Debug.LogError("TestCalling");
  
        Time.timeScale = 1;
        loadingProgress.text = 0 + " %";
        loadingFill.fillAmount = 0;
        this.GetComponent<CanvasGroup>().alpha = 0;
        this. GetComponent<CanvasGroup>().blocksRaycasts = false;
        //videoplayer.Stop();
        if (dotRoutine != null)
            StopCoroutine(dotRoutine);

        foreach (var dot in dots)
            dot.SetActive(false);

        //MaxAdsManager.Instance.HideMrec();
        //MaxAdsManager.Instance.ShowBanner();

    }


    private IEnumerator DotAnimation()
    {
        int index = 0;

        while (true)
        {
            // Turn all off if we've reached the end
            if (index >= dots.Length)
            {
                foreach (var dot in dots)
                    dot.SetActive(false);
                index = 0;
            }

            // Enable next dot
            dots[index].SetActive(true);
            index++;

            yield return new WaitForSeconds(dotInterval);
        }
        yield return new WaitForSeconds(1f);
    }
}