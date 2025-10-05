using UnityEngine;
using Unity.Netcode;
using System.Collections;
using System;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;

public class LobbyManager : NetworkBehaviour
{
    public static LobbyManager Instance { get; private set; }
    public static event Action<NetworkObject> OnPlayerSpawned;

    private NetworkManager networkManager;
    private GameSettingsManager gameSettingsManager;

    [Header("Data & Prefabs")]
    [SerializeField] private SpaceshipDatabaseSO shipDatabase;
    [SerializeField] private PilotsDatabaseSO pilotDatabase;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject gameSettingsPrefab;
    public PilotsDatabaseSO PilotsDatabase => pilotDatabase;

    [Header("Scene Configuration")]
    [SerializeField] private string multiplayerSceneName = "GameScene";

    [Header("Spawning Configuration")]
    [Tooltip("The radius from the center within which players will spawn.")]
    [SerializeField] private float spawnRadius = 20f;

    private GameMode _selectedGameMode;
    private readonly Dictionary<ulong, SpaceshipSO> playerShipSelections = new();
    private readonly Dictionary<ulong, PilotSO> playerPilotSelections = new();
    private SpaceshipFactionSO playerFactionSelections;
    private readonly List<Vector3> availableSpawnPoints = new();

    public override void OnNetworkSpawn()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        networkManager = NetworkManager.Singleton;
        networkManager.ConnectionApprovalCallback += ApprovalCheck;
        networkManager.SceneManager.OnLoadEventCompleted += OnSceneLoadComplete;

        if (IsServer)
        {
            _selectedGameMode = GameMode.Mode3v3;
            SpawnGameSettings();

            networkManager.OnClientConnectedCallback += ServerHandleClientConnected;
            networkManager.OnClientDisconnectCallback += ServerHandleClientDisconnect;

            ServerHandleClientConnected(NetworkManager.ServerClientId);
        }
    }

    public override void OnNetworkDespawn()
    {
        if (networkManager != null)
        {
            networkManager.ConnectionApprovalCallback -= ApprovalCheck;
            if (networkManager.SceneManager != null)
            {
                networkManager.SceneManager.OnLoadEventCompleted -= OnSceneLoadComplete;
            }

            if (IsServer)
            {
                networkManager.OnClientConnectedCallback -= ServerHandleClientConnected;
                networkManager.OnClientDisconnectCallback -= ServerHandleClientDisconnect;
            }
        }
    }

    public SpaceshipDatabaseSO GetShipDatabase()
    {
        return shipDatabase;
    }

    private void ServerHandleClientConnected(ulong clientId)
    {
        if (shipDatabase != null && shipDatabase.allFactions.Count > 0 && shipDatabase.allFactions[0].availableShips.Count > 0)
        {
            playerShipSelections[clientId] = shipDatabase.allFactions[0].availableShips[0];
            Debug.Log($"Client {clientId} connected. Added to dictionary with default ship.");
        }
    }

    private void ServerHandleClientDisconnect(ulong clientId)
    {
        if (playerShipSelections.ContainsKey(clientId))
        {
            playerShipSelections.Remove(clientId);
            Debug.Log($"Client {clientId} disconnected. Removed from dictionary.");
        }
    }
    [ServerRpc(RequireOwnership = false)]
    public void SelectedArmyServerRpc(string armyName, ServerRpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;

        SpaceshipFactionSO selectedFaction = shipDatabase.allFactions
            .FirstOrDefault(s => s.factionName == armyName);

        if (selectedFaction != null && playerShipSelections.ContainsKey(clientId))
        {
            playerFactionSelections = selectedFaction;
            Debug.Log($"Server received ship selection from Client {clientId}: {selectedFaction}");
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SelectShipServerRpc(string shipName, ServerRpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;

        SpaceshipSO selectedShip = playerFactionSelections.availableShips
            .FirstOrDefault(s => s.shipName == shipName);

        if (selectedShip != null && playerShipSelections.ContainsKey(clientId))
        {
            playerShipSelections[clientId] = selectedShip;
            Debug.Log($"Server received ship selection from Client {clientId}: {shipName}");
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SelectedPilotServerRpc(string pilotName , ServerRpcParams rpcParams = default)
    {
        ulong clientId = rpcParams.Receive.SenderClientId;

        PilotSO selectedPilot = pilotDatabase.pilots
            .FirstOrDefault(s => s.pilotName == pilotName);

        if (selectedPilot != null && playerPilotSelections.ContainsKey(clientId))
        {
            playerPilotSelections[clientId] = selectedPilot;
            Debug.Log($"Server received ship selection from Client {clientId}: {pilotName}");
        }
    }

    private void SpawnGameSettings()
    {
        if (gameSettingsPrefab != null)
        {
            GameObject gameSettingsInstance = Instantiate(gameSettingsPrefab);
            gameSettingsInstance.GetComponent<NetworkObject>().Spawn();
            gameSettingsManager = gameSettingsInstance.GetComponent<GameSettingsManager>();
        }
    }

    public void StartGame()
    {
        if (!IsServer) return;

        if (gameSettingsManager != null)
        {
            gameSettingsManager.SetNetowrkTuningProfileServerRpc(_selectedGameMode);
        }

        networkManager.SceneManager.LoadScene(multiplayerSceneName, LoadSceneMode.Single);
    }

    /// <summary>
    /// Generates a list of random, non-overlapping spawn points in a circle.
    /// </summary>
    private void GenerateSpawnPoints()
    {
        availableSpawnPoints.Clear();
        int numberOfPoints = networkManager.ConnectedClientsIds.Count;

        for (int i = 0; i < numberOfPoints; i++)
        {
            Vector2 randomPoint2D = UnityEngine.Random.insideUnitCircle * spawnRadius;

            Vector3 centerPosition = GameObject.Find("SpawnCenter").transform.position;
            Vector2 spawnPoint = centerPosition + (Vector3)randomPoint2D;

            availableSpawnPoints.Add(spawnPoint);
        }
    }

    private void OnSceneLoadComplete(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (IsServer && sceneName == multiplayerSceneName)
        {
            // First, generate a unique spawn point for every connected player.
            GenerateSpawnPoints();

            int spawnIndex = 0;
            foreach (ulong clientId in networkManager.ConnectedClientsIds)
            {
                if (playerShipSelections.ContainsKey(clientId) && spawnIndex < availableSpawnPoints.Count)
                {
                    // Pass the assigned spawn point to the spawning coroutine.
                    StartCoroutine(SpawnPlayerAndAssignData(clientId, availableSpawnPoints[spawnIndex]));
                    spawnIndex++;
                }
            }
        }
    }

    private void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        response.Approved = true;
        response.CreatePlayerObject = false;
        response.PlayerPrefabHash = null;
    }

    private IEnumerator SpawnPlayerAndAssignData(ulong clientId, Vector3 spawnPosition)
    {
        SpaceshipSO shipToSpawn = playerShipSelections[clientId];

        // Instantiate the player at the designated spawn position with no rotation.
        GameObject playerInstance = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);

        NetworkObject playerNetObj = playerInstance.GetComponent<NetworkObject>();
        playerNetObj.SpawnAsPlayerObject(clientId, true);

        yield return new WaitUntil(() => playerNetObj.IsSpawned);

        string factionName = "";
        foreach (var faction in shipDatabase.allFactions)
        {
            if (faction.availableShips.Contains(shipToSpawn))
            {
                factionName = faction.factionName;
                break;
            }
        }

        if (string.IsNullOrEmpty(factionName))
        {
            Debug.LogError($"Could not find faction for selected ship: {shipToSpawn.shipName}", this);
            Destroy(playerInstance);
            yield break;
        }

        if (playerInstance.TryGetComponent<SpaceshipController>(out var sc))
        {
            sc.SetShipData(factionName, shipToSpawn.shipName);
            sc.FactionData = shipDatabase.GetFactionByName(factionName);
        }
        else
        {
            Debug.LogError($"Player prefab is missing the SpaceshipController component!", this);
            Destroy(playerInstance);
            yield break;
        }

        OnPlayerSpawned?.Invoke(playerNetObj);
        Debug.Log($"Player for Client ID: {clientId} is fully spawned with ship {shipToSpawn.shipName} at {spawnPosition}.");
    }
}