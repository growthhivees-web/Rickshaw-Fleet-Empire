using System;
using UnityEngine;

namespace RickshawFleetEmpire
{
    public enum GameState { Menu, Playing, Paused }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Settings")]
        public float offlineEarningsCapHours = 8f;
        public float autosaveInterval = 60f;

        public GameState CurrentState { get; private set; } = GameState.Menu;
        public bool IsPlaying => CurrentState == GameState.Playing;

        private float autosaveTimer;
        private bool isInitialized;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            InitializeGame();
        }

        private void Update()
        {
            if (!isInitialized || !IsPlaying) return;
            autosaveTimer += Time.deltaTime;
            if (autosaveTimer >= autosaveInterval)
            {
                autosaveTimer = 0f;
                SaveGame();
            }
        }

        public void InitializeGame()
        {
            if (isInitialized) return;
            SaveSystem.LoadGame();
            ApplyOfflineEarnings();
            isInitialized = true;
            SetState(GameState.Playing);
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
            Time.timeScale = newState == GameState.Paused ? 0f : 1f;
        }

        public void PauseGame() => SetState(GameState.Paused);
        public void ResumeGame() => SetState(GameState.Playing);

        private void ApplyOfflineEarnings()
        {
            float elapsed = SaveSystem.SecondsSinceLastSave();
            if (elapsed <= 60f) return;
            float capped = Mathf.Min(elapsed, offlineEarningsCapHours * 3600f);
            float income = EconomyManager.Instance != null
                ? EconomyManager.Instance.IncomePerSecond : 0f;
            float earned = income * capped;
            if (earned <= 0f || EconomyManager.Instance == null) return;
            EconomyManager.Instance.AddCash(earned);
            UIManager.Instance?.ShowOfflineEarnings(earned, capped);
        }

        public void SaveGame()
        {
            if (!isInitialized) return;
            SaveSystem.SaveGame();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveGame();
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }
    }
}
