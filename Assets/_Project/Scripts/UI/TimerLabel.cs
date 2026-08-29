using System;
using LegacyOfWar.Core;
using TMPro;
using UnityEngine;

namespace LegacyOfWar.UI
{
    public class TimerLabel : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private long _endUtcTicks;
        private bool _active;

        public void StartCountdown(long endUtcTicks)
        {
            _endUtcTicks = endUtcTicks;
            _active = true;
        }

        public void Stop()
        {
            _active = false;
            if (label != null)
            {
                label.text = string.Empty;
            }
        }

        private void Update()
        {
            if (!_active || label == null)
            {
                return;
            }

            var remainingSeconds = (_endUtcTicks - GameClock.UtcNowTicks) / (double)TimeSpan.TicksPerSecond;
            if (remainingSeconds <= 0)
            {
                label.text = "Ready";
                _active = false;
                return;
            }

            label.text = FormatTime(remainingSeconds);
        }

        public static string FormatTime(double seconds)
        {
            var span = TimeSpan.FromSeconds(seconds);
            return span.TotalHours >= 1
                ? $"{(int)span.TotalHours:D2}:{span.Minutes:D2}:{span.Seconds:D2}"
                : $"{span.Minutes:D2}:{span.Seconds:D2}";
        }
    }
}
