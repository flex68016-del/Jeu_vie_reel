using UnityEngine;

namespace LomeLife.World
{
    /// <summary>
    /// PNJ (CDC §12.8) : deux roles distincts.
    /// - Ambiance : derive aleatoire dans un rayon, aucune interaction metier.
    /// - Secours : PNJ de secours clairement identifie (DisplayLabel "PNJ"), limite, ne doit
    ///   jamais detourner une demande acceptee par un joueur qualifie (CDC §5 / AGENTS §2).
    ///
    /// NOTE : le tag Unity "NPC" doit etre ajoute dans ProjectSettings/TagManager.asset
    /// a la premiere ouverture du projet (Unity genere le fichier de settings).
    /// </summary>
    public class NPCController : MonoBehaviour
    {
        public enum NpcKind
        {
            Ambiance,
            Secours
        }

        [Header("Role")]
        [SerializeField] private NpcKind _kind = NpcKind.Ambiance;

        [Header("Ambiance : derive")]
        [SerializeField] private float _wanderRadius = 6f;
        [SerializeField] private float _walkSpeed = 1.5f;
        [SerializeField] private float _waitMinSeconds = 2f;
        [SerializeField] private float _waitMaxSeconds = 6f;

        public NpcKind Kind => _kind;

        /// <summary>Label d'identification visible dans l'UI/debug — "PNJ" pour les PNJ de secours.</summary>
        public string DisplayLabel => _kind == NpcKind.Secours ? "PNJ" : "Citoyen";

        private Vector3 _anchorPosition;
        private Vector3 _targetPosition;
        private float _waitTimer;
        private bool _isWaiting = true;

        private void Start()
        {
            _anchorPosition = transform.position;
            _targetPosition = transform.position;
            _waitTimer = Random.Range(_waitMinSeconds, _waitMaxSeconds);
        }

        private void Update()
        {
            if (_isWaiting)
            {
                _waitTimer -= Time.deltaTime;
                if (_waitTimer <= 0f)
                {
                    PickNewTarget();
                }
                return;
            }

            Vector3 toTarget = _targetPosition - transform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude < 0.3f)
            {
                _isWaiting = true;
                _waitTimer = Random.Range(_waitMinSeconds, _waitMaxSeconds);
                return;
            }

            Vector3 direction = toTarget.normalized;
            transform.position += direction * _walkSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), 6f * Time.deltaTime);
        }

        private void PickNewTarget()
        {
            Vector2 offset = Random.insideUnitCircle * _wanderRadius;
            _targetPosition = _anchorPosition + new Vector3(offset.x, 0f, offset.y);
            _isWaiting = false;
        }
    }
}
