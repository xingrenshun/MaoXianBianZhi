using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUISpawner : SingletonDoNotDestroy<LevelUISpawner>
{

    [Header("Panel Prefabs")]
    public GameObject levelCompletePrefab;
    public GameObject levelFailedPrefab;

    [Header("Canvas Parent")]
    public Transform uiParentCanvas; // Assign your Canvas in Inspector

    private GameObject levelCompletePanel;
    private GameObject levelFailedPanel;



    public void InstantiatePanels(Transform CanvasforGettingChild,CanvasType typeofPanel,Action OnNextButtonClick,Action OnRetrybuttonClick,Action OnHomeButtonClick)
    {

        uiParentCanvas = CanvasforGettingChild;
        Canvas canvas = uiParentCanvas.GetComponent<Canvas>();
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.worldCamera = null; // clear camera reference
        }
        //if (typeofPanel == CanvasType.LevelComplete){

        //    if (levelCompletePrefab && uiParentCanvas)
        //        levelCompletePanel = Instantiate(levelCompletePrefab, uiParentCanvas);

        //    ShowComplete(OnNextButtonClick,OnHomeButtonClick);
        //    HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Heavy);

        //}
        //else if (typeofPanel == CanvasType.LevelFailed){

        //    if (levelFailedPrefab && uiParentCanvas)
        //        levelFailedPanel = Instantiate(levelFailedPrefab, uiParentCanvas);

        //    ShowFailed(OnRetrybuttonClick,OnHomeButtonClick);
        //    HapticManager.Instance.PlayHaptic(HapticManager.HapticType.Heavy);

        //}
        //AdManager.Instance.isGameplayActive = false;
        switch (typeofPanel)
        {
            case CanvasType.LevelComplete:
                if (levelCompletePanel == null)
                    levelCompletePanel = Instantiate(levelCompletePrefab, uiParentCanvas);
                else
                    levelCompletePanel.SetActive(true);

                ShowComplete(OnNextButtonClick, OnHomeButtonClick);
                break;

            case CanvasType.LevelFailed:
                if (levelFailedPanel == null)
                    levelFailedPanel = Instantiate(levelFailedPrefab, uiParentCanvas);
                else
                    levelFailedPanel.SetActive(true);

                ShowFailed(OnRetrybuttonClick, OnHomeButtonClick);
                break;
        }


        PlayerPrefs.SetInt("PlayAppOpen", 1);

    }



    public void ShowComplete( Action onNext = null,Action OnHomeCick=null)
    {
        levelCompletePanel.SetActive(true);

        //Text scoreText = levelCompletePanel.transform.Find("ScoreText")?.GetComponent<Text>();
        //if (scoreText != null && score >= 0)
        //    scoreText.text = "Score: " + score;

        //Button nextBtn = levelCompletePanel.transform.Find("NextButton")?.GetComponent<Button>();
        ////Button retryBtn = levelCompletePanel.transform.Find("RetryButton")?.GetComponent<Button>();
        //Button HomeButton = levelCompletePanel.transform.Find("HomeButton")?.GetComponent<Button>();


        Button nextBtn = FindChildButton(levelCompletePanel.transform, "NextButton");
        //Button retryBtn = FindChildButton(levelCompletePanel.transform, "RetryButton");
        Button homeBtn = FindChildButton(levelCompletePanel.transform, "HomeButton");

        if (nextBtn != null)
        {
            nextBtn.onClick.RemoveAllListeners();
            nextBtn.onClick.AddListener(() => onNext?.Invoke());
        }

        //if (retryBtn != null)
        //{
        //    retryBtn.onClick.RemoveAllListeners();
        //    retryBtn.onClick.AddListener(() => onRetry?.Invoke());
        //}
        if(homeBtn != null)
        {
            homeBtn.onClick.RemoveAllListeners();
            homeBtn.onClick.AddListener(() => OnHomeCick?.Invoke());
        }

        PlayerPrefs.SetInt("PlayAppOpen", 1);
    }



    public void ShowFailed( Action onRetry = null, Action OnHomeCick = null)
    {
        Debug.LogError("Showing Failed");

        levelFailedPanel.SetActive(true);

        Button retryBtn = FindChildButton(levelFailedPanel.transform, "RetryButton");
        Button homeBtn = FindChildButton(levelFailedPanel.transform, "HomeButton");

        if (retryBtn != null)
        {
            retryBtn.onClick.RemoveAllListeners();
            retryBtn.onClick.AddListener(() => onRetry?.Invoke());
        }

        if (homeBtn != null)
        {
            homeBtn.onClick.RemoveAllListeners();
            homeBtn.onClick.AddListener(() => OnHomeCick?.Invoke());

        }
    }


    private Button FindChildButton(Transform parent, string childName)
    {
        Debug.LogError("Finding Child");
        Button[] allButtons = parent.GetComponentsInChildren<Button>(true); // true = include inactive
        foreach (Button btn in allButtons)
        {
            if (btn.name == childName)
                return btn;
        }
        Debug.LogWarning("Button not found: " + childName);
        return null;
    }

}

public enum CanvasType
{
    LevelComplete,
    LevelFailed
}
