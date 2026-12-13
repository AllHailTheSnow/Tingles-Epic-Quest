using UnityEngine;

public class RoomTransitionManager : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private DungeonCameraController dungeonCamera;

    [Header("Transition Manager")]
    [SerializeField, Min(0.1f)] private float doorEntryOffset = 1.5f;
    [SerializeField, Min(0f)] private float transitionCooldown = 0.25f;

    [SerializeField] private DungeonRoomManager roomManager;

    private Vector2 roomSpacing;
    private float nextTransitionTime;

    public void SetRoomSpacing(Vector2 spacing)
    {
        roomSpacing = spacing;
    }

    public bool TryTransition(Transform player, Vector2Int currentRoom, Vector2Int direction)
    {
        if (player == null)
        {
            return false;
        }

        if (Time.time < nextTransitionTime)
        {
            return false;
        }

        //Calculate the destination rooms grid coordinate
        Vector2Int destinationRoom = currentRoom + direction;

        Vector2 destinationCentre = new Vector2(destinationRoom.x * roomSpacing.x, destinationRoom.y * roomSpacing.y);

        //Calculate how far inside the destination room the player should appear
        float horizontalInset = Mathf.Max(0f, roomSpacing.x * 0.5f - doorEntryOffset);
        float verticalInset = Mathf.Max(0f, roomSpacing.y * 0.5f - doorEntryOffset);

        //Position the player on the opposite side of the room
        Vector2 entryOffset = new Vector2(-direction.x * horizontalInset, -direction.y * verticalInset);
        Vector2 destinationPosition = destinationCentre + entryOffset;


        //Move the player using RigidBody when available
        Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();

        if (roomManager == null)
        {
            Debug.LogError("RommTransitionManager: Room Manager is miising!");
            return false;
        }

        if (roomManager.CurrentRoom == null || roomManager.CurrentRoom.GridPosition != currentRoom)
        {
            return false;
        }

        if (roomManager.CurrentRoom.DoorsLocked)
            return false;

        if (playerBody != null)
        {
            playerBody.position = destinationPosition;
        }
        else
        {
            player.position = new Vector3(destinationPosition.x, destinationPosition.y, player.position.z);
        }

        roomManager.EnterRoom(destinationRoom);

        //Move the camera to the destination room if assigned
        if(dungeonCamera != null)
        {
            dungeonCamera.MoveToRoom(destinationCentre);
        }

        //Set cooldown before another transition
        nextTransitionTime = Time.time + transitionCooldown;

        Debug.Log($"Player transitioned from {currentRoom} to {destinationRoom}");

        return true;
    }
}
