using UnityEngine;
using Unity.Netcode;

public class NetworkBootstrapper : MonoBehaviour
{
    [SerializeField] private NetworkManager networkManager;
    [SerializeField] private GameObject lobbyManagerPrefab; // Drag your new LobbyManager.prefab here

    private void Start()
    {
        if (LobbyLauncher.Instance == null)
        {
            Debug.LogError("Bootstrapper cannot function without a LobbyLauncher instance!");
            return;
        }

        // We subscribe to this event to know when the server is ACTUALLY ready.
        networkManager.OnServerStarted += SpawnLobbyManager;

        if (LobbyLauncher.Instance.LaunchMode == LaunchMode.CreateLobby)
        {
            networkManager.StartHost();
        }
        else if (LobbyLauncher.Instance.LaunchMode == LaunchMode.JoinLobby)
        {
            networkManager.StartClient();
        }
    }

    private void SpawnLobbyManager()
    {
        // This only runs on the server, after StartHost() has completed.
        Debug.Log("Server has started. Spawning LobbyManager...");
        GameObject lobbyManagerInstance = Instantiate(lobbyManagerPrefab);
        lobbyManagerInstance.GetComponent<NetworkObject>().Spawn();
    }

    private void OnDestroy()
    {
        if (networkManager != null)
        {
            networkManager.OnServerStarted -= SpawnLobbyManager;
        }
    }
}