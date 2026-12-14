using System;
using UnityEngine;

namespace LomeLife.World
{
    /// <summary>
    /// Meteo simple de la zone (CDC §11.2 : pluie = circulation ralentie, ambiance modifiee).
    /// Prototype : machine a etats locale avec transitions aleatoires ;
    /// TODO(cdc): source serveur pour que tous les joueurs d'une zone voient la meme meteo.
    /// </summary>
    public class WeatherManager : MonoBehaviour
    {
        public enum WeatherState
        {
            Clear,
            Overcast,
            Rain
        }

        [Header("Transitions")]
        [SerializeField] private Vector2 _stateDurationRange = new Vector2(60f, 180f);
        [SerializeField] private float _rainChance = 0.25f;

        public WeatherState CurrentWeather { get; private set; } = WeatherState.Clear;

        /// <summary>Facteur multiplicateur de vitesse de deplacement sous la pluie (CDC §11.2).</summary>
        public float MoveSpeedFactor => CurrentWeather == WeatherState.Rain ? 0.85f : 1f;

        public event Action<WeatherState> WeatherChanged;

        private float _timeUntilNextChange;

        private void Start()
        {
            _timeUntilNextChange = UnityEngine.Random.Range(_stateDurationRange.x, _stateDurationRange.y);
        }

        private void Update()
        {
            _timeUntilNextChange -= Time.deltaTime;
            if (_timeUntilNextChange <= 0f)
            {
                RollNextWeather();
                _timeUntilNextChange = UnityEngine.Random.Range(_stateDurationRange.x, _stateDurationRange.y);
            }
        }

        private void RollNextWeather()
        {
            WeatherState next;
            float roll = UnityEngine.Random.value;
            if (roll < _rainChance)
            {
                next = WeatherState.Rain;
            }
            else if (roll < _rainChance + 0.35f)
            {
                next = WeatherState.Overcast;
            }
            else
            {
                next = WeatherState.Clear;
            }

            if (next != CurrentWeather)
            {
                CurrentWeather = next;
                WeatherChanged?.Invoke(next);
            }
        }
    }
}
