using System;
using UnityEngine;

namespace LomeLife.World
{
    /// <summary>
    /// Horloge commune de la zone de simulation (CDC §11.1). Proposition de depart :
    /// une journee virtuelle = 48 minutes reelles — parametre a tester, pas une decision.
    /// TODO(cdc): la source de verite horaire doit venir du serveur (autoritaire, CDC §12.6) ;
    /// ce composant jouera alors le role d'horloge locale synchronisee.
    /// </summary>
    public class TimeManager : MonoBehaviour
    {
        [Header("Parametres (CDC §11.1)")]
        [Tooltip("Duree reelle d'une journee virtuelle complete, en minutes.")]
        [SerializeField] private float _dayLengthMinutes = 48f;

        [Tooltip("Heure de depart du cycle (0-24).")]
        [SerializeField] private float _startHour = 8f;

        [Tooltip("Le cycle s'execute-t-il ?")]
        [SerializeField] private bool _isRunning = true;

        /// <summary>Heure virtuelle courante (0-24 h).</summary>
        public float TimeOfDayHours { get; private set; }

        /// <summary>Jour virtuel ecoule depuis le debut de la session.</summary>
        public int DayCount { get; private set; }

        public bool IsDaytime => TimeOfDayHours >= 6f && TimeOfDayHours < 18f;

        public event Action<float> TimeChanged;
        public event Action<int> DayChanged;

        private void Start()
        {
            TimeOfDayHours = _startHour;
            DayCount = 1;
        }

        private void Update()
        {
            if (!_isRunning)
            {
                return;
            }

            // 24 h virtuelles / _dayLengthMinutes minutes reelles.
            float hoursPerSecond = 24f / (_dayLengthMinutes * 60f);
            TimeOfDayHours += hoursPerSecond * Time.deltaTime;

            if (TimeOfDayHours >= 24f)
            {
                TimeOfDayHours -= 24f;
                DayCount++;
                DayChanged?.Invoke(DayCount);
            }

            TimeChanged?.Invoke(TimeOfDayHours);
        }

        public void SetRunning(bool running)
        {
            _isRunning = running;
        }

        /// <summary>Texte d'affichage HH:MM pour le HUD.</summary>
        public string FormatTime()
        {
            int hours = Mathf.FloorToInt(TimeOfDayHours);
            int minutes = Mathf.FloorToInt((TimeOfDayHours - hours) * 60f);
            return $"{hours:00}:{minutes:00}";
        }
    }
}
