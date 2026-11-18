using UnityEngine;

public class DungeonCameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField, Min(0.01f)] private float transitionDuration = 0.4f;

    private Vector3 targetPosition;
    private Vector3 startPosition;

    private float transitionTimer;
    private bool isTransitioning;

    private void Awake()
    {
        targetPosition = transform.position;
    }

    private void Update()
    {
        if (!isTransitioning)
            return;

        transitionTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(transitionTimer / transitionDuration);

        //Creates a softer start and finish so camera doesn't look like its being dragged across the floor by an angry toddler
        float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

        transform.position = Vector3.Lerp(startPosition, targetPosition, smoothProgress);

        if (progress >= 1f)
        {
            transform.position = targetPosition;
            isTransitioning = false;
        }
    }

    public void MoveToRoom(Vector2 roomCentre)
    {
        startPosition = transform.position;

        targetPosition = new Vector3(roomCentre.x, roomCentre.y, transform.position.z);

        transitionTimer = 0f;

        isTransitioning = true;
    }

    public void SnapToRoom(Vector2 roomCentre)
    {
        isTransitioning = false;

        transform.position = new Vector3(roomCentre.x, roomCentre.y, transform.position.z);

        targetPosition = transform.position;
    }
}
