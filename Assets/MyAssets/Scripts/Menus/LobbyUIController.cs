using UnityEngine;
using UnityEngine.UIElements;
using Unity.Netcode;
using System.Collections.Generic;
using System.Linq;

public class LobbyUIController : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    private DropdownField shipsDropdown, armyDropdown, pilotDropdown;
    private Button selectAndStartBtn;
    private Label shipRoleName, pilotName, pilotDescription;
    private VisualElement selectedShipImage, shipRoleImage, pilotPicture;
    private SpaceshipDatabaseSO shipDatabase;
    private bool isInitialized = false;

    void Start()
    {
        InvokeRepeating(nameof(TryInitialize), 0.1f, 0.1f);
    }
    private void TryInitialize()
    {
        if (isInitialized || LobbyManager.Instance == null)
        {
            return;
        }

        isInitialized = true;
        CancelInvoke(nameof(TryInitialize));

        this.shipDatabase = LobbyManager.Instance.GetShipDatabase();
        if (this.shipDatabase == null)
        {
            Debug.LogError("Ship Database is null! Cannot populate UI.", this);
            return;
        }

        var root = uiDocument.rootVisualElement;
        armyDropdown = root.Q<DropdownField>("ArmyDropdown");
        shipsDropdown = root.Q<DropdownField>("ShipsDropdown");
        pilotDropdown = root.Q<DropdownField>("PilotDropdown");
        pilotName = root.Q<Label>("PilotName");
        shipRoleName = root.Q<Label>("ShipClassName");

        pilotDescription = root.Q<Label>("PilotDescription");
        selectedShipImage = root.Q<VisualElement>("SelectedShipImage");
        pilotPicture = root.Q<VisualElement>("PilotPicture");
        shipRoleImage = root.Q<VisualElement>("ShipClassImage");
        selectAndStartBtn = root.Q<Button>("SelectAndStartBtn");

        ClearSelectionUI();

        List<string> shipNames = shipDatabase.allFactions.SelectMany(f => f.availableShips).Select(s => s.shipName).ToList();
        shipsDropdown.choices = shipNames;
        shipsDropdown.index = 0;

        armyDropdown.RegisterValueChangedCallback(OnArmySelectionChanged);
        shipsDropdown.RegisterValueChangedCallback(OnShipSelectionChanged);
        pilotDropdown.RegisterValueChangedCallback(OnPilotSelectionChanged);
        selectAndStartBtn.RegisterCallback<ClickEvent>(OnStartGameClick);

        selectAndStartBtn.style.display = NetworkManager.Singleton.IsServer ? DisplayStyle.Flex : DisplayStyle.None;

        if (LobbyManager.Instance != null)
        {
            armyDropdown.choices = shipDatabase.allFactions
                .Select(f => f.factionName)
                .ToList();
            armyDropdown.index = 0;

            UpdateShipsDropdown(shipDatabase.allFactions[0]);

            var pilotDb = LobbyManager.Instance.PilotsDatabase;
            if (pilotDb != null)
            {
                pilotDropdown.choices = pilotDb.pilots
                    .Select(p => p.pilotName)
                    .ToList();
                pilotDropdown.index = 0;
            }

            string initialShip = shipsDropdown.value;
            LobbyManager.Instance.SelectShipServerRpc(initialShip);
            Debug.Log($"Initial ship selection: {initialShip}. Sending to server.");
        }
    }

    private void ClearSelectionUI()
    {
        if (pilotName != null) pilotName.text = string.Empty;
        if (shipRoleName != null) shipRoleName.text = string.Empty;
        if (pilotDescription != null) pilotDescription.text = string.Empty;

        if (selectedShipImage != null) selectedShipImage.style.backgroundImage = null;
        if (shipRoleImage != null) shipRoleImage.style.backgroundImage = null;
        if (pilotPicture != null) pilotPicture.style.backgroundImage = null;
    }

    private void OnArmySelectionChanged(ChangeEvent<string> evt)
    {
        LobbyManager.Instance.SelectedArmyServerRpc(evt.newValue);
        var faction = shipDatabase.allFactions.FirstOrDefault(f => f.factionName == evt.newValue);
        if (faction != null) UpdateShipsDropdown(faction);
    }
    private void UpdateShipsDropdown(SpaceshipFactionSO faction)
    {
        shipsDropdown.choices = faction.availableShips
            .Select(s => s.shipName)
            .ToList();
        shipsDropdown.index = 0;
    }
    private void OnShipSelectionChanged(ChangeEvent<string> evt)
    {
        if (LobbyManager.Instance != null)
        {
            LobbyManager.Instance.SelectShipServerRpc(evt.newValue);
            UpdateSelectedShipInfo(evt.newValue);
            Debug.Log($"Selected ship: {evt.newValue}. Sending to server.");
        }
    }

    private void UpdateSelectedShipInfo(string shipName)
    {
        var ship = shipDatabase.allFactions
            .SelectMany(f => f.availableShips)
            .FirstOrDefault(s => s.shipName == shipName);

        if (ship != null && ship.spaceshipSprite != null)
            selectedShipImage.style.backgroundImage = new StyleBackground(ship.spaceshipSprite);

        if (ship != null && ship.portraitSprite != null)
            shipRoleImage.style.backgroundImage = new StyleBackground(ship.portraitSprite);

        shipRoleName.text = ship.shipRole.ToString();

    }

    private void OnPilotSelectionChanged(ChangeEvent<string> evt)
    {
        if (LobbyManager.Instance != null)
        {
            LobbyManager.Instance.SelectedPilotServerRpc(evt.newValue);
            UpdateSelectedPilotInfo(evt.newValue);
            Debug.Log($"Pilot of the ship: {evt.newValue}. Sending to server.");
        }
    }

    private void UpdateSelectedPilotInfo(string pilotName)
    {
        var pilotDb = LobbyManager.Instance.PilotsDatabase;
        var pilot = pilotDb.pilots.FirstOrDefault(p => p.pilotName == pilotName);

        if (pilot != null)
        {
            this.pilotName.text = pilot.pilotName;
            pilotDescription.text = pilot.bio;
            pilotPicture.style.backgroundImage = new StyleBackground(pilot.portraitSprite);
        }
    }

    private void OnStartGameClick(ClickEvent evt)
    {
        if (LobbyManager.Instance != null && NetworkManager.Singleton.IsServer)
        {
            LobbyManager.Instance.StartGame();
        }
    }
}