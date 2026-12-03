using System;
using UnityEngine;

namespace ScrewPuzzleTemplate
{
    /// <summary>
    /// 广告加载器。
    /// 实际播放统一走 AdManager -> TikTokPlatform -> TTSDK 的抖音激励视频，
    /// 不自行实现/伪造奖励回调，避免「没播广告就发奖励」。
    /// </summary>
    public class AdsLoader : Singleton<AdsLoader>
    {
        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }

        /// <summary>
        /// 播放激励视频。只有完整看完才回调 true。
        /// </summary>
        public void ShowRewarded(Action<bool> callback = null)
        {
            PlayRewarded(callback);
        }

        /// <summary>
        /// 静态入口：不依赖场景里是否存在 AdsLoader 实例。
        /// 之前的写法是 AdsLoader.Instance.ShowRewarded(...)，一旦关卡预制体里没带 AdsLoader
        /// （或者它已被销毁），点击就直接 NullReferenceException，表现为「点了没反应、广告不弹」。
        /// </summary>
        public static void PlayRewarded(Action<bool> callback)
        {
            var manager = AdManager.Instance;
            if (manager == null)
            {
                Debug.LogError("[广告] 找不到 AdManager，无法播放激励视频");
                callback?.Invoke(false);
                return;
            }

            bool done = false;
            manager.ShowRewardedVideoAd(
                () =>
                {
                    if (done) return;
                    done = true;
                    callback?.Invoke(true);
                },
                (errMsg) =>
                {
                    if (done) return;
                    done = true;
                    Debug.LogWarning($"[广告] 激励视频未完成：{errMsg}");
                    callback?.Invoke(false);
                });
        }
    }
}
