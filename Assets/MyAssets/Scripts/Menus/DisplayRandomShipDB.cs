using UnityEngine;
using UnityEngine.UIElements;

public class DisplayRandomShipDB : MonoBehaviour
{
    public static DisplayRandomShipDB instance;

    [Header("Data")]
    [SerializeField] private SpaceshipDatabaseSO spaceshipDatabase;

    [Header("UI References")]
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private MainMenuController mainMenuController;

    private SpaceshipSO selectedShip;

    private Button startGameButton;
    private Button serverBrowserButton;
    private Button quitButton;
    private Button exploreButton;
    private Button settingsButton;
    private Label tooltipLabel;
    private VisualElement shipDisplayElement, ShipDisplayOuterFrame;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        instance = this;
    }

    public void InitializeShipDisplay()
    {
        uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError("UI Document is not assigned.");
            return;
        }

        mainMenuController = GetComponent<MainMenuController>();

        if (mainMenuController == null)
        {
            Debug.LogError("MainMenuController component is not found on the same GameObject.");
            return;
        }
        var root = uiDocument.rootVisualElement;

        startGameButton = mainMenuController.hostButton;
        serverBrowserButton = mainMenuController.joinButton;
        exploreButton = mainMenuController.exploreButton;
        settingsButton = mainMenuController.settingsButton;
        quitButton = mainMenuController.quitButton;

        ShipDisplayOuterFrame = root.Q<VisualElement>("ShipDisplay-OuterFrame");
        shipDisplayElement = root.Q<VisualElement>("ShipDisplay-Image");
        tooltipLabel = root.Q<Label>("Tooltip");

        if (shipDisplayElement == null)
        {
            Debug.LogError("Could not find the VisualElement named 'ShipDisplay-Image' in the UI Document! Check your UXML names.");
        }

        tooltipLabel?.BringToFront();

        startGameButton?.RegisterCallback<ClickEvent>(OnShipDisplay);
        serverBrowserButton?.RegisterCallback<ClickEvent>(OnShipDisplay);
        exploreButton?.RegisterCallback<ClickEvent>(OnShipDisplay);
        settingsButton?.RegisterCallback<ClickEvent>(OnShipDisplay);
        quitButton?.RegisterCallback<ClickEvent>(OnShipDisplay);
        ShipDisplayOuterFrame?.RegisterCallback<ClickEvent>(OnShipDisplay);
        ShipDisplayOuterFrame?.RegisterCallback<PointerEnterEvent>(OnPointerEnter);
        ShipDisplayOuterFrame?.RegisterCallback<PointerLeaveEvent>(OnPointerLeaveShipDisplay);
        ShipDisplayOuterFrame?.RegisterCallback<PointerMoveEvent>(OnPointerMoveOverShipDisplay);

        GetRandomShip();
    }

    private void OnDisable()
    {
        startGameButton?.UnregisterCallback<ClickEvent>(OnShipDisplay);
        serverBrowserButton?.UnregisterCallback<ClickEvent>(OnShipDisplay);
        quitButton?.UnregisterCallback<ClickEvent>(OnShipDisplay);
        exploreButton?.UnregisterCallback<ClickEvent>(OnShipDisplay);
        settingsButton?.UnregisterCallback<ClickEvent>(OnShipDisplay);
        ShipDisplayOuterFrame?.UnregisterCallback<ClickEvent>(OnShipDisplay);
    }

    private void OnShipDisplay(ClickEvent evt)
    {
        GetRandomShip();
    }

    private void OnPointerEnter(PointerEnterEvent evt)
    {
        if (tooltipLabel != null && selectedShip != null)
        {
            tooltipLabel.text = selectedShip.shipName;
            tooltipLabel.style.display = DisplayStyle.Flex;
        }
    }

    private void OnPointerMoveOverShipDisplay(PointerMoveEvent evt)
    {
        if (tooltipLabel != null)
        {
            tooltipLabel.style.left = evt.position.x + 15;
            tooltipLabel.style.top = evt.position.y - 35;
        }
    }

    private void OnPointerLeaveShipDisplay(PointerLeaveEvent evt)
    {
        if (tooltipLabel != null)
        {
            tooltipLabel.style.display = DisplayStyle.None;
        }
    }

    public void GetRandomShip()
    {
        if (spaceshipDatabase == null || spaceshipDatabase.GetTotalShipCount() == 0)
        {
            Debug.LogWarning("Spaceship Database is empty or not assigned.");
            return;
        }
        
        var spaceShips = spaceshipDatabase.GetAllShips().ToArray();
        int randomIndex = Random.Range(0, spaceShips.Length);

        selectedShip = spaceShips[randomIndex];

        tooltipLabel.text = selectedShip.shipName;

        DisplayShip(selectedShip);
    }

    private void DisplayShip(SpaceshipSO spaceship)
    {
        if (shipDisplayElement == null)
        {
            Debug.LogError("Ship Display Element is not assigned.");
            return;
        }

        Debug.Log($"Selecting ship: {spaceship.shipName}");

        if (shipDisplayElement != null && spaceship.spaceshipSprite != null)
        {
            shipDisplayElement.style.backgroundImage = new StyleBackground(spaceship.spaceshipSprite);
        }
        else
        {
            if (spaceship.spaceshipSprite == null) Debug.LogError("Spaceship sprite is not assigned.");
            if (shipDisplayElement == null) Debug.LogError("Ship Display Element is not assigned.");
        }
    }
}
