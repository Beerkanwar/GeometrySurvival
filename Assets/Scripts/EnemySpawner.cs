using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour {
    public static EnemySpawner Instance; // The Singleton

    [Header("Pool Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int amountToPool = 20;

    private List<GameObject> pooledObjects = new List<GameObject>();
    private float respawnTimer = 1f;
    private float lastSpawnTime = 0f;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        }
    }

    private void Start() {
        // PRE-WARMING: Instantiate everything now so we don't lag later.
        for (int i = 0; i < amountToPool; i++) {
            GameObject obj = Instantiate(enemyPrefab);
            obj.SetActive(false); // Put it to sleep
            pooledObjects.Add(obj); // Add to shelf
        }
    }

    public GameObject GetPooledObject() {
        // 1. Search the shelf for a sleeping object
        for (int i = 0; i < pooledObjects.Count; i++) {
            if (!pooledObjects[i].activeInHierarchy) {
                return pooledObjects[i]; // Found one!
            }
        }
        return null;
    }

    private void Update() {
        if(Time.time - lastSpawnTime >= respawnTimer) {
            SpawnEnemy(GetPooledObject());
            lastSpawnTime = Time.time;
        }
    }

    public void SpawnEnemy(GameObject enemy) {
        if (enemy == null) return;
        Vector3 spawnPos = new Vector3(Random.Range(-10, 10), 0.5f, Random.Range(-10, 10));
        enemy.transform.position = spawnPos;
        enemy.SetActive(true);
    }
}
