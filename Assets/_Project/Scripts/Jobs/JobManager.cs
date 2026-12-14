using System;
using System.Collections.Generic;
using UnityEngine;
using LomeLife.ScriptableObjects.Settings;

namespace LomeLife.Jobs
{
    /// <summary>
    /// Metiers du joueur : catalogue (JobData), metier actif unique, reputation par metier.
    /// CDC §5.4 : un seul metier actif a la fois. La progression reelle est serveur-autoritaire ;
    /// ce manager ne fait qu'afficher et soumettre des intentions.
    /// </summary>
    public class JobManager : MonoBehaviour
    {
        [Header("Catalogue")]
        [SerializeField] private JobData[] _availableJobs;

        public IReadOnlyList<JobData> AvailableJobs => _availableJobs;
        public JobData ActiveJob { get; private set; }

        /// <summary>Reputation locale par jobId (cache non autoritaire, rafraichi par le backend).</summary>
        private readonly Dictionary<string, float> _reputation = new Dictionary<string, float>();

        public event Action<JobData> ActiveJobChanged;

        public JobData FindJob(string jobId)
        {
            if (_availableJobs == null)
            {
                return null;
            }
            foreach (var job in _availableJobs)
            {
                if (job != null && job.jobId == jobId)
                {
                    return job;
                }
            }
            return null;
        }

        /// <summary>Active un metier (zemidjan, directeur…). Un seul actif a la fois.</summary>
        public bool SetActiveJob(JobData job)
        {
            if (job == null)
            {
                return false;
            }

            ActiveJob = job;
            if (!_reputation.ContainsKey(job.jobId))
            {
                _reputation[job.jobId] = job.baseReputation;
            }
            ActiveJobChanged?.Invoke(job);
            return true;
        }

        public void ClearActiveJob()
        {
            ActiveJob = null;
            ActiveJobChanged?.Invoke(null);
        }

        /// <summary>Retourne la reputation connue localement (defaut = baseReputation du JobData).</summary>
        public float GetReputation(string jobId)
        {
            if (_reputation.TryGetValue(jobId, out float value))
            {
                return value;
            }
            var job = FindJob(jobId);
            return job != null ? job.baseReputation : 0f;
        }

        /// <summary>Met a jour le cache local depuis une donnee serveur — jamais l'inverse.</summary>
        public void ApplyServerReputation(string jobId, float reputation)
        {
            _reputation[jobId] = Mathf.Clamp(reputation, 0f, 100f);
        }
    }
}
