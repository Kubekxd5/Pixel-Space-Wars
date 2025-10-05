using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class TestSpawner : MonoBehaviour
{
    public static TestSpawner Instance { get; private set; }

    [Header("Data")]
    [SerializeField] private SpaceshipDatabaseSO shipDatabase;
    [SerializeField] private ShipRoleDatabaseSO rolesDatabase;
    public SpaceshipDatabaseSO ShipDatabase => shipDatabase;
    public ShipRoleDatabaseSO RolesDatabase => rolesDatabase;

    [SerializeField] private PilotsDatabaseSO pilotDatabase;
    public PilotsDatabaseSO PilotDatabase => pilotDatabase;

    [SerializeField] private GameObject playerPrefab;

    [Header("Testing")]
    [Tooltip("The ship that will be spawned for players in this test scene.")]
    [SerializeField] private SpaceshipSO shipToSpawnForTesting;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        NetworkManager.Singleton.ConnectionApprovalCallback += ApprovalCheck;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.ConnectionApprovalCallback -= ApprovalCheck;
        }
    }

    private void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        response.Approved = true;

        response.CreatePlayerObject = false;

        response.PlayerPrefabHash = null;

        StartCoroutine(SpawnPlayerAndAssignData(request.ClientNetworkId));
    }

    private IEnumerator SpawnPlayerAndAssignData(ulong clientId)
    {
        Debug.Log($"LobbyManager: Starting SpawnPlayer coroutine for Client ID: {clientId}");

        yield return null;

        GameObject playerInstance = Instantiate(playerPrefab);
        NetworkObject playerNetObj = playerInstance.GetComponent<NetworkObject>();
        playerNetObj.SpawnAsPlayerObject(clientId, true);

        yield return new WaitUntil(() => playerNetObj.IsSpawned);

        Debug.Log($"LobbyManager: SpawnAsPlayerObject successful for Client ID: {clientId}. Object name: {playerInstance.name}");

        string factionName = "";
        foreach (var faction in shipDatabase.allFactions)
        {
            if (faction.availableShips.Contains(shipToSpawnForTesting))
            {
                factionName = faction.factionName;
                break;
            }
        }

        if (string.IsNullOrEmpty(factionName))
        {
            Debug.LogError($"Could not find faction for test ship: {shipToSpawnForTesting.shipName}", this);
            yield break;
        }

        playerInstance.GetComponent<SpaceshipController>().SetShipData(factionName, shipToSpawnForTesting.shipName);
        playerInstance.GetComponent<SpaceshipController>().FactionData = ShipDatabase.GetFactionByName(factionName);
    }
}