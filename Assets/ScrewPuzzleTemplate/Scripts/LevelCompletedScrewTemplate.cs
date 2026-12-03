using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ScrewPuzzleTemplate;
public class LevelCompletedScrewTemplate : Singleton<LevelCompletedScrewTemplate>
{
    public GameObject LevelCompletedPanel;
    public GameObject LevelFailPanel;

    

    [Header("Level Complete")]
    public Button NextButton;
    //public Button ReplayButton;

    public Button HomeButton;

    [Header("Level Fail")]
    public Button ReplayButtonFail;
    public Button HomeButtonFail;

    [Header("Box Unlock ")]
    public GameObject AdtoUNlockPanel;
    public Button UnlockWithEconomy;
    public Button unlockbywatchingad;

    public Text TargetCoin;

    public GameObject notenoughcoinspanel;



    IEnumerator  Start()
    {
        yield return new WaitUntil(() => UpdateCoinsUI.Instance);
        UpdateCoinsUI.Instance.coinTarget = TargetCoin.GetComponent<RectTransform>();
        UpdateCoinsUI.Instance.AddTextElement(TargetCoin);

        NextButton.onClick.RemoveAllListeners();
        //ReplayButton.onClick.RemoveAllListeners();
        HomeButton.onClick.RemoveAllListeners();
        ReplayButtonFail.onClick.RemoveAllListeners();
        HomeButtonFail.onClick.RemoveAllListeners();

        NextButton.onClick.AddListener(onnextButton);
        //ReplayButton.onClick.AddListener(restartgame);
        HomeButton.onClick.AddListener(gotohome);
        ReplayButtonFail.onClick.AddListener(restartgame);
        HomeButtonFail.onClick.AddListener(gotohome);





    }



    public void OnLevelCompleted()
    {
        UserInteractions.instance.gameObject.SetActive(false);

        LevelCompletedPanel.SetActive(true);

        //MaxAdsManager.Instance.ShowInterstitial();

    }

    public void OnLevelFail()
    {
        UserInteractions.instance.gameObject.SetActive(false);
        LevelFailPanel.SetActive(true);
        //MaxAdsManager.Instance.ShowInterstitial();

    }


    public void onnextButton()
    {
        HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Medium);

        UpdateCoinsUI.Instance.AddCoins(50);
        StartCoroutine(waitadd());

    }

    IEnumerator waitadd()
    {
        yield return new WaitForSeconds(1.5f);
        restartgame();
    }
    

    public void restartgame()
    {
        HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Medium);

        LoadingScript.Instance.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gotohome()
    {
        HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Medium);
        PlayerPrefs.SetInt("PlayAppOpen", 1);

        LoadingScript.Instance.LoadScene("MainMenu");

    }
}
