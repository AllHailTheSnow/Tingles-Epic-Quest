using System.Collections.Generic;
using UnityEngine;

public class RoomEncounter : MonoBehaviour
{
    [Header("Enemies")]
    [SerializeField] private EnemyController enemyPrefab;
    [SerializeField] private int minEnemies = 2;
    [SerializeField] private int maxEnemies = 4;

    [Header("Spawning")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform enemyContainer;

    private RoomController room;
    private readonly HashSet<Health> livingenemies = new();
    private bool hasStarted;
    public int RemainingEnemies => livingenemies.Count;

    private void Awake()
    {
        room = GetComponent<RoomController>();
    }

    public void StartEncounter(Transform player)
    {
        if (hasStarted)
            return;

        hasStarted = true;

        if (enemyPrefab == null || spawnPoints.Length == 0 || enemyContainer == null || player == null)
        {
            Debug.LogError("Invalid room setup", this);

            room.ClearRoom();
            return;
        }

        int minimum = Mathf.Clamp(minEnemies, 0, spawnPoints.Length);
        int maximum = Mathf.Clamp(maxEnemies, minimum, spawnPoints.Length);
        int enemyCount = Random.Range(minimum, maximum + 1);
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        for (int i = 0; i < enemyCount; i++)
        {
            int index = Random.Range(0, availablePoints.Count);
            Transform spawnPoint = availablePoints[index];
            availablePoints.RemoveAt(index);
            SpawnEnemy(spawnPoint, player);
        }

        if (livingenemies.Count == 0)
        {
            room.ClearRoom();
        }
        else
        {
            room.SetDoorsLocked(true);
        }
    }

    private void SpawnEnemy(Transform spawnPoint, Transform player)
    {
        EnemyController enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity, enemyContainer);

        enemy.Initialise(player);
        Health enemyHealth = enemy.GetComponent<Health>();
        livingenemies.Add(enemyHealth);

        enemyHealth.OnDeath += () => HandleEnemyDeath(enemyHealth);
    }

    private void HandleEnemyDeath(Health enemyHealth)
    {
        if (!livingenemies.Remove(enemyHealth))
            return;

        Debug.Log($"Enemies remaining: {livingenemies.Count}");

        if (livingenemies.Count == 0)
        {
            room.ClearRoom();
        }
    }
}
