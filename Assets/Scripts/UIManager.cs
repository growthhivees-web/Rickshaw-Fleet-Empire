using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace RickshawFleetEmpire
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("HUD")]
        public TMP_Text cashText;
        public TMP_Text incomeText;
        public TMP_Text fareText;
        public TMP_Text boostText;

        [Header("Buttons")]
        public Button boostButton;
        public Button rewardButton;
        public Button shopButton;
        public Button closeShopButton;

        [Header("Panels")]
        public GameObject shopPanel;
        public GameObject offlinePanel;
        public TMP_Text offlineEarningsText;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            EconomyManager economy = EconomyManager.Instance;
            if (economy != null)
            {
                economy.OnCashChanged += UpdateCashDisplay;
                economy.OnIncomeChanged += UpdateIncomeDisplay;
                UpdateCashDisplay(economy.Cash);
                UpdateIncomeDisplay(economy.IncomePerSecond);
            }
            if (boostButton != null) boostButton.onClick.AddListener(OnBoostButtonClicked);
            if (rewardButton != null) rewardButton.onClick.AddListener(OnRewardButtonClicked);
            if (shopButton != null) shopButton.onClick.AddListener(() => SetPanel(shopPanel, true));
            if (closeShopButton != null) closeShopButton.onClick.AddListener(() => SetPanel(shopPanel, false));
        }

        private void UpdateCashDisplay(float cash)
        {
            if (cashText != null) cashText.text = "₹" + Mathf.FloorToInt(cash).ToString("N0");
        }

        private void UpdateIncomeDisplay(float income)
        {
            if (incomeText != null) incomeText.text = "₹" + income.ToString("F1") + "/s";
            if (fareText != null && EconomyManager.Instance != null) fareText.text = "Fare: ₹" + EconomyManager.Instance.Fare.ToString("F0");
        }

        public void ShowOfflineEarnings(float earned, float secondsAway)
        {
            if (offlinePanel != null) offlinePanel.SetActive(true);
            if (offlineEarningsText != null) offlineEarningsText.text = "Welcome back! You earned ₹" + Mathf.FloorToInt(earned).ToString("N0") + " while you were away.";
        }

        public void SetPanel(GameObject panel, bool show)
        {
            if (panel != null) panel.SetActive(show);
        }

        private void OnBoostButtonClicked()
        {
            EconomyManager.Instance?.ActivateBoost();
            if (boostText != null) boostText.text = "2x BOOST ACTIVE!";
        }

        private void OnRewardButtonClicked()
        {
            if (AdManager.Instance != null) AdManager.Instance.ShowRewardedAd(OnRewardedAdWatched);
        }

        private void OnRewardedAdWatched()
        {
            EconomyManager.Instance?.ActivateBoost();
            if (boostText != null) boostText.text = "2x BOOST ACTIVE!";
        }

        private void OnDestroy()
        {
            EconomyManager economy = EconomyManager.Instance;
            if (economy == null) return;
            economy.OnCashChanged -= UpdateCashDisplay;
            economy.OnIncomeChanged -= UpdateIncomeDisplay;
        }
    }
}
