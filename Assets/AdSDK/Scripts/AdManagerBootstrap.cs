using UnityEngine;

/// <summary>
/// 广告管理器引导。
/// 本工程没有任何场景挂载 AdManager（Splash / ScrewGame 里都没有），
/// 导致 AdManager.Instance 一直为 null，所有激励视频调用直接失败。
/// 这里在首个场景加载前自动创建一个常驻实例，保证广告链路可用。
///
/// 因为 AdManager 是运行时代码创建的，Inspector 里改不了它的字段，
/// 所以 AppID / 广告位统一在这里配置。
/// </summary>
public static class AdManagerBootstrap
{
    /// <summary>本工程抖音小游戏 AppID（取自 tt-minigame/project.config.json）。</summary>
    public const string MiniGameAppId = "ttaeead8573094f4bd02";

    /// <summary>
    /// 激励视频广告位 ID。
    /// 去「抖音开放平台 → 小游戏后台 → 变现能力 → 广告变现 → 激励视频」创建广告位，
    /// 拿到像 "xxxxx" 这样的 ID 填这里（不是小游戏 AppID）。
    /// 留空时 AdManager 会退回到模板自带的示例广告位，那个广告位不属于本小游戏，
    /// 真机上会报「无合适广告」/ 1004 之类的错误。
    /// </summary>
    public const string RewardedAdUnitId = "";

    /// <summary>插屏广告位 ID，留空则不启用插屏。</summary>
    public const string InterstitialAdUnitId = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void EnsureAdManager()
    {
        if (AdManager.Instance != null)
        {
            return;
        }

        var go = new GameObject("[AdManager]");
        var ad = go.AddComponent<AdManager>();
        Object.DontDestroyOnLoad(go);

        if (!string.IsNullOrEmpty(MiniGameAppId))
        {
            ad.AppId = MiniGameAppId;
        }

        if (!string.IsNullOrEmpty(RewardedAdUnitId))
        {
            ad.videoAdIdList.Clear();
            ad.videoAdIdList.Add(RewardedAdUnitId);
        }

        if (!string.IsNullOrEmpty(InterstitialAdUnitId))
        {
            ad.interAdIdList.Clear();
            ad.interAdIdList.Add(InterstitialAdUnitId);
        }

        Debug.Log("[广告] 自动创建 AdManager（场景中未挂载）");
    }
}
