using UnityEngine;
using UnityEngine.SceneManagement;

public enum LaunchMode
{
    NotSet,
    CreateLobby,
    JoinLobby
}

public class LobbyLauncher : MonoBehaviour
{
    public static LobbyLauncher Instance { get; private set; }

    public LaunchMode LaunchMode { get; private set; } = LaunchMode.NotSet;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Launch(LaunchMode mode, string sceneName)
    {
        this.LaunchMode = mode;
        SceneManager.LoadScene(sceneName);
    }
}