using System;
using System.Collections.Generic;
using UnityEngine;

namespace LomeLife.UI
{
    /// <summary>
    /// Telephone virtuel (CDC §10) : coquille UI et navigation entre applications.
    /// Apps du prototype (CDC §10.1) : Lomé Connect, TogoRide, JobLomé, Lomé Market,
    /// Lomé Bank, Lomé Maps, Lomé Services, Lomé Events, Messages.
    ///
    /// Communication (CDC §10.2) : AUCUN chat libre — uniquement des phrases
    /// predéfinies et des emoticones. Chaque envoi est une intention validee par le serveur.
    /// </summary>
    public class VirtualPhone : MonoBehaviour
    {
        /// <summary>Definition d'une application du telephone.</summary>
        [Serializable]
        public class PhoneApp
        {
            public string appId;
            public string displayName;
            [Tooltip("GameObject du panneau UI de l'application, active/desactive par OpenApp.")]
            public GameObject panel;
        }

        [Header("Applications (CDC §10.1)")]
        [SerializeField] private PhoneApp[] _apps;

        [Header("Messages predéfinis (CDC §10.2 — pas de chat libre)")]
        [SerializeField] private string[] _quickPhrases =
        {
            "Woez ! Je suis arrive.",
            "Akpe, merci beaucoup.",
            "J'arrive dans 5 minutes.",
            "Le prix convient, on se retrouve la ?",
            "Mission terminee, paiement envoye."
        };

        public IReadOnlyList<string> QuickPhrases => _quickPhrases;

        /// <summary>App actuellement ouverte (null = ecran d'accueil).</summary>
        public PhoneApp CurrentApp { get; private set; }

        public bool IsOpen { get; private set; }

        public event Action<PhoneApp> AppOpened;
        public event Action PhoneClosed;
        /// <summary>Declenche quand le joueur envoie une phrase prédéfinie (intention -> serveur).</summary>
        public event Action<string> QuickPhraseSent;

        public void Open()
        {
            IsOpen = true;
            gameObject.SetActive(true);
        }

        public void Close()
        {
            IsOpen = false;
            CloseCurrentApp();
            PhoneClosed?.Invoke();
        }

        /// <summary>Ouvre une application par son appId (ex. "togroride", "lomebank").</summary>
        public bool OpenApp(string appId)
        {
            if (_apps == null)
            {
                return false;
            }

            foreach (var app in _apps)
            {
                if (app != null && app.appId.Equals(appId, StringComparison.OrdinalIgnoreCase))
                {
                    CloseCurrentApp();
                    CurrentApp = app;
                    if (app.panel != null)
                    {
                        app.panel.SetActive(true);
                    }
                    AppOpened?.Invoke(app);
                    return true;
                }
            }
            return false;
        }

        /// <summary>Retour a l'ecran d'accueil du telephone.</summary>
        public void CloseCurrentApp()
        {
            if (CurrentApp != null && CurrentApp.panel != null)
            {
                CurrentApp.panel.SetActive(false);
            }
            CurrentApp = null;
        }

        /// <summary>Envoie une phrase predéfinie — jamais de texte libre (CDC §10.2).</summary>
        public bool SendQuickPhrase(int phraseIndex)
        {
            if (phraseIndex < 0 || phraseIndex >= _quickPhrases.Length)
            {
                return false;
            }
            QuickPhraseSent?.Invoke(_quickPhrases[phraseIndex]);
            return true;
        }
    }
}
