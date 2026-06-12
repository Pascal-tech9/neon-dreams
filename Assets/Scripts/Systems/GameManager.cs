using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace NeonDreams.Systems
{
    /// <summary>
    /// Main game manager handling game state, saving, and loading
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        #region Singleton
        public static GameManager Instance { get; private set; }
        #endregion
        
        #region Game State
        public enum GameState
        {
            Menu,
            Playing,
            Paused,
            Dialogue,
            Hacking,
            Inventory,
            QuestLog,
            GameOver,
            Shop,
            Garage
        }
        
        [Header("Game State")]
        [SerializeField] private GameState currentState = GameState.Menu;
        [SerializeField] private GameState previousState;
        
        [Header("Time Settings")]
        [SerializeField] private float dayNightCycleSpeed = 60f;
        [SerializeField] private float currentTime = 0f; // 0-24 hours
        
        [Header("Weather")]
        [SerializeField] private WeatherType currentWeather = WeatherType.Clear;
        
        public GameState CurrentState => currentState;
        public float CurrentTime => currentTime;
        public WeatherType CurrentWeather => currentWeather;
        
        #endregion
        
        #region Player Data
        [Header("Player Data")]
        [SerializeField] private string playerName = "Wraith";
        [SerializeField] private int playerLevel = 1;
        [SerializeField] private float playerCredits = 500f;
        
        [Header("Progress")]
        [SerializeField] private List<string> completedQuests = new List<string>();
        [SerializeField] private List<string> activeQuests = new List<string>();
        [SerializeField] private Dictionary<string, int> discoveredLocations = new Dictionary<string, int>();
        
        #endregion
        
        #region Systems
        [Header("Game Systems")]
        [SerializeField] private QuestManager questManager;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private InventoryManager inventoryManager;
        [SerializeField] private SaveLoadManager saveLoadManager;
        
        #endregion
        
        #region Unity Methods
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Start()
        {
            // Initialize game
            InitializeGame();
        }
        
        private void Update()
        {
            if (currentState == GameState.Playing)
            {
                UpdateTime();
                UpdateWeather();
            }
            
            HandleInput();
        }
        
        #endregion
        
        #region Initialization
        private void InitializeGame()
        {
            Debug.Log("Initializing Neon Dreams...");
            
            // Load saved data if exists
            if (saveLoadManager != null)
            {
                saveLoadManager.LoadGame();
            }
            
            // Initialize quest manager
            if (questManager != null)
            {
                questManager.Initialize();
            }
            
            // Start in playing state
            SetGameState(GameState.Playing);
        }
        
        #endregion
        
        #region State Management
        public void SetGameState(GameState newState)
        {
            if (currentState == newState) return;
            
            previousState = currentState;
            currentState = newState;
            
            // Handle state changes
            switch (currentState)
            {
                case GameState.Playing:
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    break;
                    
                case GameState.Paused:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
                    
                case GameState.Inventory:
                case GameState.Shop:
                case GameState.QuestLog:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
                    
                case GameState.Menu:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
            }
            
            // Notify UI
            if (uiManager != null)
            {
                uiManager.OnGameStateChanged(currentState);
            }
        }
        
        public void TogglePause()
        {
            if (currentState == GameState.Paused)
                SetGameState(previousState);
            else if (currentState == GameState.Playing)
                SetGameState(GameState.Paused);
        }
        
        #endregion
        
        #region Input Handling
        private void HandleInput()
        {
            // Pause
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
            
            // Quick save/load
            if (Input.GetKeyDown(KeyCode.F5))
            {
                QuickSave();
            }
            
            if (Input.GetKeyDown(KeyCode.F9))
            {
                QuickLoad();
            }
            
            // Toggle UI with number keys
            if (Input.GetKeyDown(KeyCode.I))
            {
                SetGameState(currentState == GameState.Inventory ? GameState.Playing : GameState.Inventory);
            }
            
            if (Input.GetKeyDown(KeyCode.Q))
            {
                SetGameState(currentState == GameState.QuestLog ? GameState.Playing : GameState.QuestLog);
            }
        }
        
        #endregion
        
        #region Time System
        private void UpdateTime()
        {
            currentTime += Time.deltaTime / dayNightCycleSpeed;
            if (currentTime >= 24f)
            {
                currentTime = 0f;
                OnNewDay();
            }
        }
        
        private void OnNewDay()
        {
            Debug.Log("New day in Neo-Eden!");
            // Trigger daily events, quests, etc.
        }
        
        public string GetTimeOfDay()
        {
            if (currentTime >= 6f && currentTime < 12f) return "Morning";
            if (currentTime >= 12f && currentTime < 18f) return "Afternoon";
            if (currentTime >= 18f && currentTime < 22f) return "Evening";
            return "Night";
        }
        
        #endregion
        
        #region Weather System
        private void UpdateWeather()
        {
            // Random weather changes
            if (Random.value < 0.0001f) // Very rare
            {
                ChangeWeather((WeatherType)Random.Range(0, System.Enum.GetValues(typeof(WeatherType)).Length));
            }
        }
        
        public void ChangeWeather(WeatherType newWeather)
        {
            currentWeather = newWeather;
            
            // Apply weather effects
            switch (currentWeather)
            {
                case WeatherType.Clear:
                    RenderSettings.fog = false;
                    break;
                case WeatherType.Rain:
                    RenderSettings.fog = true;
                    RenderSettings.fogDensity = 0.02f;
                    break;
                case WeatherType.HeavyRain:
                    RenderSettings.fog = true;
                    RenderSettings.fogDensity = 0.05f;
                    break;
                case WeatherType.Fog:
                    RenderSettings.fog = true;
                    RenderSettings.fogDensity = 0.08f;
                    break;
            }
            
            Debug.Log($"Weather changed to {newWeather}");
        }
        
        #endregion
        
        #region Save/Load
        public void QuickSave()
        {
            if (saveLoadManager != null)
            {
                saveLoadManager.QuickSave();
            }
        }
        
        public void QuickLoad()
        {
            if (saveLoadManager != null)
            {
                saveLoadManager.QuickLoad();
            }
        }
        
        public void SaveGame(string saveName)
        {
            if (saveLoadManager != null)
            {
                saveLoadManager.SaveGame(saveName);
            }
        }
        
        public void LoadGame(string saveName)
        {
            if (saveLoadManager != null)
            {
                saveLoadManager.LoadGame(saveName);
            }
        }
        
        #endregion
        
        #region Player Data
        public void AddCredits(float amount)
        {
            playerCredits += amount;
            if (uiManager != null)
            {
                uiManager.ShowFloatingText($"+¥{amount}", Color.green);
            }
        }
        
        public bool SpendCredits(float amount)
        {
            if (playerCredits >= amount)
            {
                playerCredits -= amount;
                return true;
            }
            return false;
        }
        
        public void AddExperience(float amount)
        {
            // Handled by PlayerController
            Debug.Log($"+{amount} XP");
        }
        
        public void DiscoverLocation(string locationId)
        {
            if (!discoveredLocations.ContainsKey(locationId))
            {
                discoveredLocations[locationId] = 1;
                Debug.Log($"Discovered: {locationId}");
            }
            else
            {
                discoveredLocations[locationId]++;
            }
        }
        
        #endregion
        
        #region Quests
        public void StartQuest(string questId)
        {
            if (!activeQuests.Contains(questId))
            {
                activeQuests.Add(questId);
                Debug.Log($"Started quest: {questId}");
            }
        }
        
        public void CompleteQuest(string questId)
        {
            if (activeQuests.Contains(questId))
            {
                activeQuests.Remove(questId);
                if (!completedQuests.Contains(questId))
                {
                    completedQuests.Add(questId);
                }
                Debug.Log($"Completed quest: {questId}");
            }
        }
        
        #endregion
        
        #region Scene Management
        public void LoadScene(string sceneName)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
        
        public void ReloadCurrentScene()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
        
        public void QuitGame()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
        
        #endregion
    }
    
    public enum WeatherType
    {
        Clear,
        Rain,
        HeavyRain,
        Fog,
        Storm,
        Snow
    }
}
