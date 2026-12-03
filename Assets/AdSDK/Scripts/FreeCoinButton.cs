using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD 上的「免费金币」按钮：点击弹出广告确认框，看完抖音激励视频发放金币。
/// 说明：本工程没有 HyperWe 注入框架，金币走 UpdateCoinsUI（PlayerPrefs: PlayerCoins）。
/// </summary>
[RequireComponent(typeof(Button))]
public class FreeCoinButton : MonoBehaviour
{
    [SerializeField]
    private int rewardAmount = 200;

    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnClick);
        }
    }

    public void OnClick()
    {
        Debug.Log("[广告] 点击免费金币按钮，弹出激励视频确认框");
        AdConfirm.Show(GrantReward);
    }

    private void GrantReward()
    {
        if (UpdateCoinsUI.Instance == null)
        {
            Debug.LogError("[广告] 金币 UI 未初始化，无法发放奖励");
            return;
        }

        UpdateCoinsUI.Instance.AddCoins(rewardAmount);
        Debug.Log($"[广告] 激励视频完成，发放金币 {rewardAmount}");
    }
}
