using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LomeLife.Player
{
    /// <summary>
    /// Deplacement 3e personne du joueur (CharacterController) : marche, sprint, interactions
    /// par proximite. Entrees : clavier/souris + gamepad (PC) ; joystick tactile Android
    /// branche sur les memes actions via Input System (CDC §2.4).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Deplacement")]
        [SerializeField] private float _walkSpeed = 4f;
        [SerializeField] private float _sprintSpeed = 7f;
        [SerializeField] private float _rotationSpeed = 12f;
        [SerializeField] private float _gravity = -18f;

        [Header("Interactions")]
        [SerializeField] private float _interactionRange = 2.5f;
        [SerializeField] private LayerMask _interactionMask = ~0;

        private CharacterController _controller;
        private UnityEngine.Camera _mainCamera;
        private NetworkObject _networkObject;
        private float _verticalVelocity;

        public IInteractable CurrentInteractable { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _networkObject = GetComponent<NetworkObject>();
            _mainCamera = UnityEngine.Camera.main;
        }

        private void Update()
        {
            // En session réseau, seul le propriétaire du NetworkObject lit les entrées ;
            // les autres instances sont déplacées par NetworkTransform (autorité owner).
            if (_networkObject != null && _networkObject.IsSpawned && !_networkObject.IsOwner)
            {
                return;
            }

            HandleMovement();
            HandleInteraction();
        }

        private void HandleMovement()
        {
            Vector2 input = ReadMoveInput();
            bool sprint = IsSprintPressed();

            Vector3 forward = _mainCamera != null ? _mainCamera.transform.forward : transform.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = _mainCamera != null ? _mainCamera.transform.right : transform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 move = (forward * input.y + right * input.x);
            if (move.sqrMagnitude > 1f)
            {
                move.Normalize();
            }

            float speed = sprint ? _sprintSpeed : _walkSpeed;

            // Gravite simple
            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += _gravity * Time.deltaTime;

            Vector3 velocity = move * speed + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);

            // Rotation du personnage vers la direction de deplacement
            if (move.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, _rotationSpeed * Time.deltaTime);
            }
        }

        private void HandleInteraction()
        {
            CurrentInteractable = null;

            if (Physics.SphereCast(transform.position + Vector3.up, 0.3f, transform.forward,
                    out RaycastHit hit, _interactionRange, _interactionMask))
            {
                CurrentInteractable = hit.collider.GetComponentInParent<IInteractable>();
            }
            else if (Physics.OverlapSphere(transform.position, _interactionRange, _interactionMask) is { } hits)
            {
                // Repli proximite : premier IInteractable dans le rayon (comptoirs, PNJ).
                foreach (var hit2 in hits)
                {
                    var interactable = hit2.GetComponentInParent<IInteractable>();
                    if (interactable != null)
                    {
                        CurrentInteractable = interactable;
                        break;
                    }
                }
            }

            if (CurrentInteractable != null && IsInteractPressed())
            {
                CurrentInteractable.Interact();
            }
        }

        private Vector2 ReadMoveInput()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;

            Vector2 input = Vector2.zero;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
            }
            if (gamepad != null)
            {
                input += gamepad.leftStick.ReadValue();
            }

            return Vector2.ClampMagnitude(input, 1f);
        }

        private bool IsSprintPressed()
        {
            return (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed) ||
                   (Gamepad.current != null && Gamepad.current.leftStickButton.isPressed);
        }

        private bool IsInteractPressed()
        {
            return (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
                   (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
        }
    }
}
