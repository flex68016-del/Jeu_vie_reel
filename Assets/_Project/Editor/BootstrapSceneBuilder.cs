using System;
using System.Collections.Generic;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using GameBootstrap = LomeLife.Core.GameBootstrap;
using GameManager = LomeLife.Core.GameManager;
using ApiClient = LomeLife.Networking.ApiClient;
using LomeNetworkManager = LomeLife.Networking.NetworkManager;
using PlayerController = LomeLife.Player.PlayerController;
using CameraController = LomeLife.Camera.CameraController;
using JobManager = LomeLife.Jobs.JobManager;
using RequestManager = LomeLife.Jobs.RequestManager;
using MoneyManager = LomeLife.Economy.MoneyManager;
using TransportManager = LomeLife.Transport.TransportManager;
using TimeManager = LomeLife.World.TimeManager;
using WeatherManager = LomeLife.World.WeatherManager;
using NPCController = LomeLife.World.NPCController;
using VirtualPhone = LomeLife.UI.VirtualPhone;
using JobData = LomeLife.ScriptableObjects.Settings.JobData;

namespace LomeLife.Editor
{
    /// <summary>
    /// Genere la scene Bootstrap du vertical slice (CDC §12.7) : managers, reseau NGO,
    /// joueur, camera, telephone virtuel, PNJ et JobData de base. ScriptableObjects et
    /// scene sont sauvegardes dans le projet ; aucun asset existant n'est ecrase.
    /// </summary>
    public static class BootstrapSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Bootstrap.unity";
        private const string JobDataFolder = "Assets/_Project/ScriptableObjects/Settings";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player.prefab";
        private const string BackendUrl = "http://localhost:5201";

        [MenuItem("LomeLife/Build Bootstrap Scene")]
        public static void Build()
        {
            JobData[] jobs = EnsureJobDataAssets();
            GameObject playerPrefab = EnsurePlayerPrefab();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject bootstrap = CreateBootstrapRoot();
            GameObject managers = CreateManagers(bootstrap.transform, jobs);
            GameObject networking = CreateNetworking(bootstrap.transform, playerPrefab);
            GameObject cameraObject = CreateCamera(bootstrap.transform);
            GameObject phone = CreateVirtualPhone(bootstrap.transform);
            CreateWorld(bootstrap.transform);

            WireBootstrap(bootstrap, managers, networking, cameraObject, phone);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[BootstrapSceneBuilder] Scene creee : {ScenePath} ({jobs.Length} metiers, backend {BackendUrl}).");
        }

        private static GameObject CreateBootstrapRoot()
        {
            var go = new GameObject("Bootstrap");
            go.AddComponent<GameBootstrap>();
            return go;
        }

        private static GameObject CreateManagers(Transform parent, JobData[] jobs)
        {
            var go = new GameObject("Managers");
            go.transform.SetParent(parent, false);

            go.AddComponent<GameManager>();

            ApiClient api = go.AddComponent<ApiClient>();
            SetString(api, "_baseUrl", BackendUrl);

            JobManager jobManager = go.AddComponent<JobManager>();
            SetObjectArray(jobManager, "_availableJobs", jobs);

            RequestManager requestManager = go.AddComponent<RequestManager>();
            SetObject(requestManager, "_apiClient", api);

            MoneyManager moneyManager = go.AddComponent<MoneyManager>();
            SetObject(moneyManager, "_apiClient", api);

            go.AddComponent<TimeManager>();
            go.AddComponent<WeatherManager>();
            return go;
        }

        private static GameObject CreateNetworking(Transform parent, GameObject playerPrefab)
        {
            var go = new GameObject("Networking");
            go.transform.SetParent(parent, false);

            var netcode = go.AddComponent<Unity.Netcode.NetworkManager>();
            var transport = go.AddComponent<UnityTransport>();
            var wrapper = go.AddComponent<LomeNetworkManager>();

            transport.ConnectionData = new UnityTransport.ConnectionAddressData
            {
                Address = "127.0.0.1",
                Port = 7777,
                ServerListenAddress = "0.0.0.0"
            };

            netcode.NetworkConfig = new Unity.Netcode.NetworkConfig
            {
                NetworkTransport = transport,
                TickRate = 30,
                EnableSceneManagement = true,
                PlayerPrefab = playerPrefab
            };

            SetObject(wrapper, "_netcode", netcode);
            return go;
        }

        private static GameObject EnsurePlayerPrefab()
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath) != null)
            {
                AssetDatabase.DeleteAsset(PlayerPrefabPath);
            }

            var go = new GameObject("Player");
            go.tag = "Player";

            go.AddComponent<Unity.Netcode.NetworkObject>();
            var networkTransform = go.AddComponent<Unity.Netcode.Components.NetworkTransform>();
            networkTransform.AuthorityMode = Unity.Netcode.Components.NetworkTransform.AuthorityModes.Owner;

            var controller = go.AddComponent<CharacterController>();
            controller.center = new Vector3(0f, 1f, 0f);
            controller.height = 2f;
            controller.radius = 0.4f;
            controller.stepOffset = 0.4f;
            controller.skinWidth = 0.08f;
            controller.minMoveDistance = 0f;

            go.AddComponent<PlayerController>();
            CreateVisualPrimitive(PrimitiveType.Capsule, "Visual", go.transform,
                new Vector3(0f, 1f, 0f), new Vector3(0.8f, 1f, 0.8f));

            PrefabUtility.SaveAsPrefabAsset(go, PlayerPrefabPath);
            UnityEngine.Object.DestroyImmediate(go);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        }

        private static GameObject CreateCamera(Transform parent)
        {
            var go = new GameObject("Main Camera");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, 3f, -5f);
            go.tag = "MainCamera";

            var camera = go.AddComponent<UnityEngine.Camera>();
            camera.fieldOfView = 60f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 1000f;
            go.AddComponent<AudioListener>();

            go.AddComponent<CameraController>();
            return go;
        }

        private static GameObject CreateVirtualPhone(Transform parent)
        {
            var canvasGo = new GameObject("UI", typeof(RectTransform));
            canvasGo.transform.SetParent(parent, false);
            var canvasRect = (RectTransform)canvasGo.transform;
            canvasRect.anchorMin = Vector2.zero;
            canvasRect.anchorMax = Vector2.one;
            canvasRect.offsetMin = Vector2.zero;
            canvasRect.offsetMax = Vector2.zero;

            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var phoneGo = new GameObject("VirtualPhone", typeof(RectTransform));
            phoneGo.transform.SetParent(canvasGo.transform, false);
            var phoneRect = (RectTransform)phoneGo.transform;
            phoneRect.anchorMin = Vector2.zero;
            phoneRect.anchorMax = Vector2.one;
            phoneRect.offsetMin = Vector2.zero;
            phoneRect.offsetMax = Vector2.zero;

            VirtualPhone phone = phoneGo.AddComponent<VirtualPhone>();
            WirePhoneApps(phone);
            return phoneGo;
        }

        private static void WirePhoneApps(VirtualPhone phone)
        {
            string[] appIds =
            {
                "lomeconnect", "togoride", "joblome", "lomemarket", "lomebank",
                "lomemaps", "lomeservices", "lomeevents", "messages"
            };
            string[] appNames =
            {
                "Lome Connect", "TogoRide", "JobLome", "Lome Market", "Lome Bank",
                "Lome Maps", "Lome Services", "Lome Events", "Messages"
            };

            var panels = new GameObject[appIds.Length];
            for (int i = 0; i < appIds.Length; i++)
            {
                panels[i] = CreatePhonePanel(phone.transform, appNames[i]);
            }

            var so = new SerializedObject(phone);
            SerializedProperty apps = so.FindProperty("_apps");
            apps.arraySize = appIds.Length;
            for (int i = 0; i < appIds.Length; i++)
            {
                SerializedProperty app = apps.GetArrayElementAtIndex(i);
                app.FindPropertyRelative("appId").stringValue = appIds[i];
                app.FindPropertyRelative("displayName").stringValue = appNames[i];
                app.FindPropertyRelative("panel").objectReferenceValue = panels[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreatePhonePanel(Transform parent, string appName)
        {
            var panel = new GameObject(appName + " Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            var rect = (RectTransform)panel.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(24f, 24f);
            rect.offsetMax = new Vector2(-24f, -24f);

            var image = panel.GetComponent<Image>();
            image.color = new Color(0.08f, 0.08f, 0.10f, 0.92f);
            panel.SetActive(false);
            return panel;
        }

        private static void CreateWorld(Transform parent)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(parent, false);
            ground.transform.position = new Vector3(0f, 0f, 0f);
            ground.transform.localScale = new Vector3(4f, 1f, 4f);

            var directional = new GameObject("Directional Light");
            directional.transform.SetParent(parent, false);
            directional.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = directional.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.85f);
            light.intensity = 1.1f;

            var world = new GameObject("World");
            world.transform.SetParent(parent, false);

            var zemidjan = new GameObject("Zemidjan");
            zemidjan.transform.SetParent(world.transform, false);
            zemidjan.transform.position = new Vector3(4f, 0f, 4f);
            zemidjan.AddComponent<TransportManager>();
            CreateVisualPrimitive(PrimitiveType.Capsule, "Visual", zemidjan.transform,
                new Vector3(0f, 0.6f, 0f), new Vector3(0.8f, 0.6f, 1.4f));

            CreateNpc(world.transform, "NPC_Ambiance", NPCController.NpcKind.Ambiance, new Vector3(-4f, 0f, 4f));
            CreateNpc(world.transform, "NPC_Secours", NPCController.NpcKind.Secours, new Vector3(-4f, 0f, -4f));
        }

        private static void CreateNpc(Transform parent, string name, NPCController.NpcKind kind, Vector3 position)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            var controller = go.AddComponent<NPCController>();
            var so = new SerializedObject(controller);
            so.FindProperty("_kind").enumValueIndex = (int)kind;
            so.ApplyModifiedPropertiesWithoutUndo();

            var collider = go.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0f, 1f, 0f);
            collider.height = 2f;
            collider.radius = 0.4f;

            CreateVisualPrimitive(PrimitiveType.Capsule, "Visual", go.transform,
                new Vector3(0f, 1f, 0f), new Vector3(0.6f, 1f, 0.6f));
        }

        private static GameObject CreateVisualPrimitive(PrimitiveType type, string name, Transform parent, Vector3 localPosition, Vector3 localScale)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;

            var collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                UnityEngine.Object.DestroyImmediate(collider);
            }
            return go;
        }

        private static void WireBootstrap(GameObject bootstrap, GameObject managers, GameObject networking,
            GameObject cameraObject, GameObject phone)
        {
            var gameBootstrap = bootstrap.GetComponent<GameBootstrap>();
            var so = new SerializedObject(gameBootstrap);

            SetObject(so, "_gameManager", managers.GetComponent<GameManager>());
            SetObject(so, "_networkManager", networking.GetComponent<LomeNetworkManager>());
            SetObject(so, "_apiClient", managers.GetComponent<ApiClient>());
            SetObject(so, "_cameraController", cameraObject.GetComponent<CameraController>());
            SetObject(so, "_jobManager", managers.GetComponent<JobManager>());
            SetObject(so, "_requestManager", managers.GetComponent<RequestManager>());
            SetObject(so, "_moneyManager", managers.GetComponent<MoneyManager>());
            SetObject(so, "_transportManager", FindTransportManager(bootstrap.transform));
            SetObject(so, "_timeManager", managers.GetComponent<TimeManager>());
            SetObject(so, "_weatherManager", managers.GetComponent<WeatherManager>());
            SetObject(so, "_virtualPhone", phone.GetComponent<VirtualPhone>());

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static TransportManager FindTransportManager(Transform root)
        {
            return root.GetComponentInChildren<TransportManager>(true);
        }

        private static JobData[] EnsureJobDataAssets()
        {
            return new[]
            {
                EnsureJobData("Job_Zemidjan.asset", "zemidjan", "Zemidjan",
                    "Transport moto-taxi a deux roues dans la zone d'Assigame (CDC §9.1).",
                    50f),
                EnsureJobData("Job_Directeur.asset", "directeur", "Directeur / client professionnel",
                    "Publie des missions et commandes des prestations aux joueurs et entreprises (CDC §5.2).",
                    50f)
            };
        }

        private static JobData EnsureJobData(string fileName, string jobId, string displayName, string description, float baseReputation)
        {
            string path = $"{JobDataFolder}/{fileName}";
            var job = AssetDatabase.LoadAssetAtPath<JobData>(path);
            if (job == null)
            {
                job = ScriptableObject.CreateInstance<JobData>();
                AssetDatabase.CreateAsset(job, path);
            }

            job.jobId = jobId;
            job.displayName = displayName;
            job.description = description;
            job.baseReputation = baseReputation;
            EditorUtility.SetDirty(job);
            return job;
        }

        private static void SetObject(Component component, string propertyName, UnityEngine.Object value)
        {
            var so = new SerializedObject(component);
            SetObject(so, propertyName, value);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetObject(SerializedObject so, string propertyName, UnityEngine.Object value)
        {
            SerializedProperty property = so.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning($"[BootstrapSceneBuilder] Propriete introuvable : {propertyName}");
                return;
            }
            property.objectReferenceValue = value;
        }

        private static void SetString(Component component, string propertyName, string value)
        {
            var so = new SerializedObject(component);
            SerializedProperty property = so.FindProperty(propertyName);
            if (property != null)
            {
                property.stringValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetObjectArray(Component component, string propertyName, UnityEngine.Object[] values)
        {
            var so = new SerializedObject(component);
            SerializedProperty property = so.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning($"[BootstrapSceneBuilder] Propriete introuvable : {propertyName}");
                return;
            }
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var scene in scenes)
            {
                if (scene.path == scenePath)
                {
                    return;
                }
            }

            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
