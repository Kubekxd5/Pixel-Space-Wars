using UnityEngine;
using TMPro;
using Unity.Netcode;

public class SimpleTestUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;

 /*   void Update()
    {
        var localPlayerController = NetworkMovementController.LocalInstance;

        if (!NetworkManager.Singleton.IsConnectedClient)
        {
            statusText.text = "Status: Disconnected";
        }
        else if (localPlayerController == null)
        {
            statusText.text = "Status: Connected, waiting for player spawn...";
        }
        else
        {
            statusText.text = $"Mode: {LobbyManager.Instance.CurrentGameMode.Value}\n" +
                              $"Send Rate: {localPlayerController.CurrentSendRate}\n" +
                              $"Correction Speed: {localPlayerController.CurrentCorrectionSpeed}\n" +
                              $"Error Threshold: {localPlayerController.CurrentErrorThreshold}";
        }
    }

    public void OnHost3v3() => LobbyManager.Instance.Create3v3Lobby();
    public void OnHost4v4() => LobbyManager.Instance.Create4v4Lobby();
    public void OnHost5v5() => LobbyManager.Instance.Create5v5Lobby();
    public void OnHost6v6() => LobbyManager.Instance.Create6v6Lobby();
    public void OnHost7v7() => LobbyManager.Instance.Create7v7Lobby();
    public void OnHost8v8() => LobbyManager.Instance.Create8v8Lobby();
    public void OnClient() => NetworkManager.Singleton.StartClient();
    public void OnStartGame() => LobbyManager.Instance.StartGame();*/
}
