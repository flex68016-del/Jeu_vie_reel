using UnityEngine;
using UnityEngine.InputSystem;

namespace LomeLife.Camera
{
    /// <summary>
    /// Camera 3e personne avec bascule premiere/troisieme personne (touche C ou bouton UI — CDC §2.4).
    /// Souris : clic droit pour orbiter. Tactile Android : glisser sur l'ecran pour orbiter
    /// (le joystick virtuel de deplacement est gere par PlayerController via Input System).
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public enum ViewMode
        {
            ThirdPerson,
            FirstPerson
        }

        [Header("Cibles")]
        [SerializeField] private Transform _target;

        [Header("Distances")]
        [SerializeField] private float _thirdPersonDistance = 4.5f;
        [SerializeField] private float _firstPersonHeight = 1.6f;
        [SerializeField] private float _minDistance = 1f;
        [SerializeField] private float _maxDistance = 8f;

        [Header("Orbit")]
        [SerializeField] private float _orbitSensitivity = 3f;
        [SerializeField] private float _touchOrbitSensitivity = 0.15f;
        [SerializeField] private float _minPitch = -30f;
        [SerializeField] private float _maxPitch = 60f;
        [SerializeField] private float _positionSmooth = 12f;

        public ViewMode Mode { get; private set; } = ViewMode.ThirdPerson;
        public event System.Action<ViewMode> ModeChanged;

        private float _yaw;
        private float _pitch = 15f;
        private float _currentDistance;

        private void Awake()
        {
            _yaw = transform.eulerAngles.y;
            _currentDistance = _thirdPersonDistance;
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                TryAcquireTarget();
                if (_target == null)
                {
                    return;
                }
            }

            HandleOrbitInput();
            ApplyView();
        }

        /// <summary>Cible = joueur local en session réseau, sinon le GameObject tagué "Player" hors session.</summary>
        private void TryAcquireTarget()
        {
            var netcode = Unity.Netcode.NetworkManager.Singleton;
            if (netcode != null && netcode.IsListening)
            {
                var localPlayer = netcode.LocalClient != null ? netcode.LocalClient.PlayerObject : null;
                if (localPlayer != null)
                {
                    _target = localPlayer.transform;
                }
                return;
            }

            var player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                _target = player.transform;
            }
        }

        /// <summary>Bascule 1re/3e personne — appele par la touche C ou un bouton UI.</summary>
        public void ToggleViewMode()
        {
            Mode = Mode == ViewMode.ThirdPerson ? ViewMode.FirstPerson : ViewMode.ThirdPerson;
            ModeChanged?.Invoke(Mode);
        }

        /// <summary>Orbite depuis un bouton UI tactile (delta de drag en pixels).</summary>
        public void OrbitFromTouch(Vector2 deltaPixels)
        {
            _yaw += deltaPixels.x * _touchOrbitSensitivity;
            _pitch = Mathf.Clamp(_pitch - deltaPixels.y * _touchOrbitSensitivity, _minPitch, _maxPitch);
        }

        private void HandleOrbitInput()
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                _yaw += delta.x * _orbitSensitivity * Time.deltaTime * 10f;
                _pitch = Mathf.Clamp(_pitch - delta.y * _orbitSensitivity * Time.deltaTime * 10f, _minPitch, _maxPitch);
            }

            // Molette : distance camera (3e personne uniquement)
            if (mouse != null && Mode == ViewMode.ThirdPerson)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    _thirdPersonDistance = Mathf.Clamp(_thirdPersonDistance - scroll * 0.01f, _minDistance, _maxDistance);
                }
            }
        }

        private void ApplyView()
        {
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);

            if (Mode == ViewMode.FirstPerson)
            {
                Vector3 headPosition = _target.position + Vector3.up * _firstPersonHeight;
                transform.SetPositionAndRotation(headPosition, rotation);
            }
            else
            {
                Vector3 desired = _target.position + Vector3.up * _firstPersonHeight
                    - rotation * Vector3.forward * _thirdPersonDistance;

                // Empêche la caméra de passer sous le sol
                if (desired.y < 0.3f)
                {
                    desired.y = 0.3f;
                }

                transform.position = Vector3.Lerp(transform.position, desired, _positionSmooth * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotation, _positionSmooth * Time.deltaTime);
            }
        }
    }
}
