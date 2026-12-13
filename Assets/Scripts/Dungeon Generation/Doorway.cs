using UnityEngine;

public class Doorway : MonoBehaviour
{
    [SerializeField] private GameObject blocker;
    private bool isLocked;

    private Vector2Int roomPosition;
    private Vector2Int direction;

    private RoomTransitionManager transitionManager;

    public void initialise(Vector2Int room, Vector2Int doorDirection, RoomTransitionManager manager)
    {
        roomPosition = room;
        direction = doorDirection;
        transitionManager = manager;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLocked)
            return;

        Rigidbody2D playerBody = other.attachedRigidbody;

        Transform player = playerBody != null ? playerBody.transform : other.transform;

        if (!player.CompareTag("Player"))
        {
            return;
        }

        if (transitionManager == null)
        {
            Debug.LogError("Transition manager is not set for the doorway.");
            return;
        }

        transitionManager.TryTransition(player, roomPosition, direction);
    }

    public void SetLocked(bool locked)
    {
        isLocked = locked;

        if (blocker != null)
        {
            blocker.SetActive(locked);
        }

        BoxCollider2D trigger = GetComponent<BoxCollider2D>();

        if (trigger != null)
        {
            trigger.enabled = !locked;
        }
    }
}
