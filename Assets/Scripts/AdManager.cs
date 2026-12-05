using System;
using UnityEngine;
#if GOOGLE_MOBILE_ADS
using GoogleMobileAds.Api;
#endif

namespace RickshawFleetEmpire
{
    public class AdManager : MonoBehaviour
    {
        public static AdManager Instance { get; private set; }

        // REAL AdMob IDs (Farhan ke AdMob account se, 2026-12-05). Sab real hain — App Open unit abhi nahi bana.
        private const string AppId = "ca-app-pub-8429524595311542~7743200479";
        private const string BannerId = "ca-app-pub-8429524595311542/1868232273";
        private const string RewardedId = "ca-app-pub-8429524595311542/6160499375";  // REAL — plain Rewarded unit, 2026-12-05
        private const string RewardedInterstitialId = "ca-app-pub-8429524595311542/1077894782"; // REAL — AdMob mein "Rewarded interstitial" unit
        private const string InterstitialId = "ca-app-pub-8429524595311542/6430118802";

        private Action pendingRewardCallback;
        private bool isInitialized;

#if GOOGLE_MOBILE_ADS
        private BannerView bannerView;
        private RewardedAd rewardedAd;
        private InterstitialAd interstitialAd;
        private RewardedInterstitialAd rewardedInterstitialAd;
#endif

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAds();
        }

        public void InitializeAds()
        {
            if (isInitialized) return;
            isInitialized = true;
#if GOOGLE_MOBILE_ADS
            MobileAds.Initialize(initStatus => RequestBanner());
#else
            Debug.Log("[AdManager] AdMob not enabled - ads simulated. App ID: " + AppId);
#endif
        }

        public void RequestBanner()
        {
#if GOOGLE_MOBILE_ADS
            if (bannerView != null) bannerView.Destroy();
            bannerView = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
            bannerView.LoadAd(new AdRequest());
#else
            Debug.Log("[AdManager] Simulated banner ad.");
#endif
        }

        public void ShowRewardedAd(Action onReward)
        {
            pendingRewardCallback = onReward;
#if GOOGLE_MOBILE_ADS
            if (rewardedAd != null) { rewardedAd.Show(reward => GrantReward()); return; }
            RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null) { Debug.LogWarning("[AdManager] Rewarded ad failed to load."); return; }
                rewardedAd = ad;
                rewardedAd.Show(reward => GrantReward());
            });
#else
            Debug.Log("[AdManager] Simulated rewarded ad - granting reward.");
            GrantReward();
#endif
        }

        public void ShowRewardedInterstitialAd(Action onReward)
        {
            pendingRewardCallback = onReward;
#if GOOGLE_MOBILE_ADS
            if (rewardedInterstitialAd != null) { rewardedInterstitialAd.Show(reward => GrantReward()); return; }
            RewardedInterstitialAd.Load(RewardedInterstitialId, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null) { Debug.LogWarning("[AdManager] Rewarded interstitial failed to load."); return; }
                rewardedInterstitialAd = ad;
                rewardedInterstitialAd.Show(reward => GrantReward());
            });
#else
            Debug.Log("[AdManager] Simulated rewarded interstitial - granting reward.");
            GrantReward();
#endif
        }

        public void ShowInterstitial()
        {
#if GOOGLE_MOBILE_ADS
            if (interstitialAd != null) { interstitialAd.Show(); return; }
            InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null) { Debug.LogWarning("[AdManager] Interstitial failed to load."); return; }
                interstitialAd = ad;
                interstitialAd.Show();
            });
#else
            Debug.Log("[AdManager] Simulated interstitial ad.");
#endif
        }

        private void GrantReward()
        {
            Action callback = pendingRewardCallback;
            pendingRewardCallback = null;
            callback?.Invoke();
        }
    }
}
