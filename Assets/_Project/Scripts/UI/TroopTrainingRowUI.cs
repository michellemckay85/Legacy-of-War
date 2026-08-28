using LegacyOfWar.Core;
using LegacyOfWar.Military;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LegacyOfWar.UI
{
    public class TroopTrainingRowUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_InputField countInput;
        [SerializeField] private Button trainButton;
        [SerializeField] private TMP_Text queueStatusLabel;

        private TroopType _type;
        private int _tier;

        public void Bind(TroopType type, int tier)
        {
            _type = type;
            _tier = tier;

            var definition = TroopManager.Instance.Catalog.Get(type);
            var tierData = definition != null ? definition.GetTier(tier) : null;
            if (nameLabel != null)
            {
                nameLabel.text = tierData != null ? tierData.displayName : $"{type} T{tier}";
            }

            if (trainButton != null)
            {
                trainButton.onClick.RemoveAllListeners();
                trainButton.onClick.AddListener(OnTrainClicked);
            }

            RefreshQueueStatus();
        }

        private void OnEnable()
        {
            EventBus.Subscribe<TroopsTrainedEvent>(OnTroopsTrained);
            EventBus.Subscribe<TroopsQueuedEvent>(OnTroopsQueued);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<TroopsTrainedEvent>(OnTroopsTrained);
            EventBus.Unsubscribe<TroopsQueuedEvent>(OnTroopsQueued);
        }

        private void OnTrainClicked()
        {
            var count = 1;
            if (countInput != null && int.TryParse(countInput.text, out var parsed))
            {
                count = Mathf.Max(1, parsed);
            }

            TroopManager.Instance.TryQueueTraining(_type, _tier, count);
            RefreshQueueStatus();
        }

        private void RefreshQueueStatus()
        {
            if (queueStatusLabel == null || TroopManager.Instance == null)
            {
                return;
            }

            var queued = TroopManager.Instance.Queue.GetQueue(_type);
            queueStatusLabel.text = $"Queued batches: {queued.Count}";
        }

        private void OnTroopsTrained(TroopsTrainedEvent evt)
        {
            if (evt.Type == _type)
            {
                RefreshQueueStatus();
            }
        }

        private void OnTroopsQueued(TroopsQueuedEvent evt)
        {
            if (evt.Type == _type)
            {
                RefreshQueueStatus();
            }
        }
    }
}
