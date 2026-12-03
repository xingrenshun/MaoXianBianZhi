using UnityEngine;
using UnityEngine.UI;

public class UnlockByAdButton : MonoBehaviour
{
    [Header("Unlock Settings")]
    [Tooltip("Unique ID for this unlockable item (e.g. Avatar1, Avatar2).")]
    public string unlockKey = "Avatar1"; // change per button

    private Button unlockBtn;
    private bool isUnlocked;

    void Awake()
    {
        unlockBtn = GetComponent<Button>();
        unlockBtn.onClick.AddListener(OnUnlockButtonClicked);
    }

    void Start()
    {
        LoadState();
    }

    void LoadState()
    {
        // Check saved PlayerPrefs
        isUnlocked = PlayerPrefs.GetInt(unlockKey, 0) == 1;

        // Hide button if already unlocked
        gameObject.SetActive(!isUnlocked);
    }

    void SaveState()
    {
        PlayerPrefs.SetInt(unlockKey, isUnlocked ? 1 : 0);
        PlayerPrefs.Save();
    }

    void OnUnlockButtonClicked()
    {
        Debug.Log("Unlock button clicked: " + unlockKey);

        ShowRewardedAd();
    }

    void ShowRewardedAd()
    {
        // 👇 Replace this with your actual AdsHandler integration
                isUnlocked = true;
                SaveState();
                gameObject.SetActive(false); // hide button after unlock
        //MaxAdsManager.Instance.ShowRewardedAd(() =>
        //{
           
        //        Debug.Log(unlockKey + " unlocked via ad!");
           
        //});
    }
}
