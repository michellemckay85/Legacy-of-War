using LegacyOfWar.Alliance;
using LegacyOfWar.City;
using LegacyOfWar.Economy;
using LegacyOfWar.Military;
using LegacyOfWar.Monetization;
using LegacyOfWar.WorldMap;
using UnityEngine;

namespace LegacyOfWar.Core
{
    /// <summary>
    /// Boots the game, coordinates save/load ordering across subsystems, and
    /// autosaves. Expects CityGrid, ResourceManager, TroopManager, WorldMapManager,
    /// MarchController, AllianceManager and IAPManager to each exist as singleton
    /// components in the scene -- see README "Wiring the boot scene".
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        [SerializeField] private float autosaveIntervalSeconds = 30f;
        private float _autosaveTimer;

        private void Start()
        {
            LoadOrInitialize();
        }

        private void LoadOrInitialize()
        {
            var state = SaveSystem.Load();
            if (state == null)
            {
                InitializeNewGame();
            }
            else
            {
                RestoreFromState(state);
            }

            EventBus.Publish(new GameStateLoadedEvent());
        }

        private void InitializeNewGame()
        {
            CityGrid.Instance.InitializeDefaults();
            ResourceManager.Instance.InitializeDefaults();
            TroopManager.Instance.InitializeDefaults();
            WorldMapManager.Instance.InitializeDefaults();
            MarchController.Instance.InitializeDefaults();
            AllianceManager.Instance.InitializeDefaults();
            IAPManager.Instance.InitializeDefaults();
        }

        private void RestoreFromState(GameState state)
        {
            // Order matters: city must be restored before resources, since resource
            // storage capacity depends on the Warehouse's saved level.
            CityGrid.Instance.RestoreState(state.city);
            CityGrid.Instance.ProcessCompletedUpgrades();

            ResourceManager.Instance.RestoreState(state.resources);
            TroopManager.Instance.RestoreState(state.military);
            TroopManager.Instance.ProcessCompletedTraining();

            WorldMapManager.Instance.InitializeDefaults();
            if (state.worldMap != null)
            {
                WorldMapManager.Instance.ApplyDeltas(state.worldMap.tileDeltas);
            }

            MarchController.Instance.RestoreState(state.worldMap);
            MarchController.Instance.ProcessCompletedMarches();

            AllianceManager.Instance.RestoreState(state.alliance);
            IAPManager.Instance.RestoreState(state.monetization);

            var elapsedSeconds = GameClock.ElapsedSecondsSince(state.lastSaveUtcTicks);
            ResourceManager.Instance.ApplyOfflineProduction(elapsedSeconds);
        }

        private void Update()
        {
            _autosaveTimer += Time.deltaTime;
            if (_autosaveTimer < autosaveIntervalSeconds)
            {
                return;
            }

            _autosaveTimer = 0f;
            SaveGame();
        }

        public void SaveGame()
        {
            var state = new GameState
            {
                city = CityGrid.Instance.CaptureState(),
                resources = ResourceManager.Instance.CaptureState(),
                military = TroopManager.Instance.CaptureState(),
                worldMap = MarchController.Instance.CaptureState(),
                alliance = AllianceManager.Instance.CaptureState(),
                monetization = IAPManager.Instance.CaptureState()
            };
            SaveSystem.Save(state);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveGame();
            }
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }
    }
}
