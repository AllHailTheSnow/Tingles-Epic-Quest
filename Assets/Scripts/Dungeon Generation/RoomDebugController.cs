using UnityEngine;

public class RoomDebugController : MonoBehaviour
{
    [SerializeField] private DungeonRoomManager roomManager;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            if (roomManager.CurrentRoom != null)
            {
                roomManager.CurrentRoom.ClearRoom();
            }
        }
    }
}
