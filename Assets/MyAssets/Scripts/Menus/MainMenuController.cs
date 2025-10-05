using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument;

    [Header("Scene Configuration")]
    [SerializeField] private string lobbySceneName = "Lobby";
    [SerializeField] private string offlineSceneName;

    public Button hostButton;
    public Button joinButton;
    public Button exploreButton;
    public Button settingsButton;
    public Button quitButton;

    void Start()
    {
        if (Unity.Netcode.NetworkManager.Singleton != null)
        {
            Destroy(Unity.Netcode.NetworkManager.Singleton.gameObject);
        }
        if (LobbyManager.Instance != null)
        {
            Destroy(LobbyManager.Instance.gameObject);
        }

        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        hostButton = root.Q<Button>("BtnStartGame");
        joinButton = root.Q<Button>("BtnServerBrowser");
        exploreButton = root.Q<Button>("BtnExplore");
        settingsButton = root.Q<Button>("BtnSettings");
        quitButton = root.Q<Button>("BtnQuit");

        hostButton?.RegisterCallback<ClickEvent>(OnHostClick);
        joinButton?.RegisterCallback<ClickEvent>(OnJoinClick);
        exploreButton?.RegisterCallback<ClickEvent>(OnExploreClick);
        settingsButton?.RegisterCallback<ClickEvent>(OnSettingsClick);
        quitButton?.RegisterCallback<ClickEvent>(OnQuitClick);

        DisplayRandomShipDB.instance.InitializeShipDisplay();
    }

    private void OnDestroy()
    {
        hostButton?.UnregisterCallback<ClickEvent>(OnHostClick);
        joinButton?.UnregisterCallback<ClickEvent>(OnJoinClick);
        exploreButton?.UnregisterCallback<ClickEvent>(OnExploreClick);
        settingsButton?.UnregisterCallback<ClickEvent>(OnSettingsClick);
        quitButton?.UnregisterCallback<ClickEvent>(OnQuitClick);
    }

    private void OnHostClick(ClickEvent evt)
    {
        LobbyLauncher.Instance.Launch(LaunchMode.CreateLobby, lobbySceneName);
    }

    private void OnJoinClick(ClickEvent evt)
    {
        LobbyLauncher.Instance.Launch(LaunchMode.JoinLobby, lobbySceneName);
    }

    private void OnExploreClick(ClickEvent evt)
    {
        if (!string.IsNullOrEmpty(offlineSceneName))
        {
            SceneManager.LoadScene(offlineSceneName);
        }
    }

    private void OnSettingsClick(ClickEvent evt)
    {
        Debug.Log("Settings button clicked!");
    }

    private void OnQuitClick(ClickEvent evt)
    {
        Application.Quit();
    }
}