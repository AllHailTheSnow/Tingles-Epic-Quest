using UnityEngine;

public class RoomController : MonoBehaviour
{
    [Header("Room Settings")]
    [SerializeField] private Vector2Int gridPosition;
    public RoomState State { get; private set; } = RoomState.Unvisited;

    [Header("Door References")]
    [SerializeField] private GameObject northDoor;
    [SerializeField] private GameObject southDoor;
    [SerializeField] private GameObject eastDoor;
    [SerializeField] private GameObject westDoor;

    [Header("Gameplay")]
    [SerializeField] private GameObject gameplayRoot;

    public bool DoorsLocked { get; private set; }

    private RoomType roomType;

    public RoomType Type => roomType;

    public Vector2Int GridPosition => gridPosition;

    public void Initialize(Vector2Int position, DungeonLayout layout, RoomTransitionManager transitionManager)
    {
        // Set the grid position of the room
        gridPosition = position;

        // Get the room type from the layout
        roomType = layout.GetRoomType(position);

        // Check for neighboring rooms and activate/deactivate doors accordingly
        bool hasNorth = layout.ContainsRoom(position + Vector2Int.up);
        bool hasSouth = layout.ContainsRoom(position + Vector2Int.down);
        bool hasEast = layout.ContainsRoom(position + Vector2Int.right);
        bool hasWest = layout.ContainsRoom(position + Vector2Int.left);

        // Configure each doorway
        ConfigureDoor(northDoor, hasNorth, Vector2Int.up, transitionManager);
        ConfigureDoor(southDoor, hasSouth, Vector2Int.down, transitionManager);
        ConfigureDoor(eastDoor, hasEast, Vector2Int.right, transitionManager);
        ConfigureDoor(westDoor, hasWest, Vector2Int.left, transitionManager);
    }

    private void ConfigureDoor(GameObject door, bool HasNeighbour, Vector2Int direction, RoomTransitionManager transitionManager)
    {
        //Logs error if no door is set
        if (door == null)
        {
            Debug.LogError($"Missing door reference in room {gridPosition}");
            return;
        }

        //Only show doors with neighbouring rooms
        door.SetActive(HasNeighbour);

        if (!HasNeighbour)
        {
            return;
        }

        //Retrieve doorway component
        Doorway doorway = door.GetComponent<Doorway>();

        if (doorway == null)
        {
            Debug.LogError($"Doorway componant missing on {door.name}");
            return;
        }

        //Tell the doorway which room it belongs to and which direction it leads
        doorway.initialise(gridPosition, direction, transitionManager);
    }

    public void SetRoomActive(bool active)
    {
        if (gameplayRoot != null)
        {
            gameplayRoot.SetActive(active);
        }
    }

    public void EnterRoom(Transform player)
    {
        // If the room is already active or cleared, do nothing
        if (State != RoomState.Unvisited)
            return;

        // Set the room state to Active
        State = RoomState.Active;

        // Get the RoomEncounter component
        RoomEncounter encounter = GetComponent<RoomEncounter>();

        // If there is no encounter, clear the room immediately
        if (encounter == null)
        {
            ClearRoom();
            return;
        }

        // Start the encounter
        encounter.StartEncounter(player);

        Debug.Log($"Player entered room at {gridPosition}. Room state set to Active.");
    }

    public void ClearRoom()
    {
        // If the room is already cleared, do nothing
        if (State == RoomState.Cleared)
            return;

        // Set the room state to Cleared
        State = RoomState.Cleared;

        // Unlock the doors when the room is cleared
        SetDoorsLocked(false);

        Debug.Log($"Room at {gridPosition} cleared. Room state set to Cleared.");
    }

    private void SetDoorLocked(GameObject door, bool locked)
    {
        // If the door is null or inactive, do nothing
        if (door == null || !door.activeSelf)
            return;

        // Get the Doorway component and set its locked state
        Doorway doorway = door.GetComponent<Doorway>();

        // If the Doorway component is not null, set its locked state
        if (doorway != null)
        {
            doorway.SetLocked(locked);
        }
    }

    public void SetDoorsLocked(bool locked)
    {
        // Set the DoorsLocked property
        DoorsLocked = locked;

        // Set the locked state for each door
        SetDoorLocked(northDoor, locked);
        SetDoorLocked(southDoor, locked);
        SetDoorLocked(eastDoor, locked);
        SetDoorLocked(westDoor, locked);
    }
}
