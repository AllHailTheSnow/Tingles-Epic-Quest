using System.Collections.Generic;
using UnityEngine;

public class DungeonRoomManager : MonoBehaviour
{
    private readonly Dictionary<Vector2Int, RoomController> rooms = new();

    public RoomController CurrentRoom { get; private set; }

    [SerializeField] private Transform player;

    public void RegisterRoom(RoomController room)
    {
        if (room == null)
            return;

        rooms[room.GridPosition] = room;
    }

    public void EnterRoom(Vector2Int roomPosition)
    {
        if (!rooms.TryGetValue(roomPosition, out RoomController nextRoom))
        {
            Debug.LogError($"Room not registered: {roomPosition}");
            return;
        }

        if (CurrentRoom == nextRoom)
            return; ;

        if (CurrentRoom != null)
        {
            CurrentRoom.SetRoomActive(false);
        }

        CurrentRoom = nextRoom;
        CurrentRoom.SetRoomActive(true);
        CurrentRoom.EnterRoom(player);

        Debug.Log($"Entered Room: {roomPosition}");
    }

    public void ClearRooms()
    {
        rooms.Clear();
        CurrentRoom = null;
    }
}
