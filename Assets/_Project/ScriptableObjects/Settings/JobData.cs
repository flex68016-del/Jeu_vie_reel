using UnityEngine;

namespace LomeLife.ScriptableObjects.Settings
{
    /// <summary>
    /// Configuration statique d'un metier (CDC §5, §12.9). Une seule instance active par joueur
    /// a la fois (multi-metiers = acquisition multiple, usage unique — CDC §5.4).
    /// </summary>
    [CreateAssetMenu(fileName = "JobData", menuName = "LomeLife/Settings/JobData", order = 0)]
    public class JobData : ScriptableObject
    {
        [Tooltip("Identifiant unique cote backend (ex. zemidjan, directeur).")]
        public string jobId;

        [Tooltip("Nom affiche au joueur.")]
        public string displayName;

        [TextArea(2, 4)]
        public string description;

        [Tooltip("Reputation de depart a l'activation du metier.")]
        [Range(0f, 100f)]
        public float baseReputation = 50f;
    }
}
