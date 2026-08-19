using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour {
    public static ObjectPool Instance; // The Singleton

    [Header("Pool Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private int amountToPool = 20;

    // The "Shelf"
    private List<GameObject> pooledObjects = new List<GameObject>();

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        }
    }

    private void Start() {
        // PRE-WARMING: Instantiate everything now so we don't lag later.
        for (int i = 0; i < amountToPool; i++) {
            GameObject obj = Instantiate(bulletPrefab);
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

        // 2. (Optional) If we ran out, create a new one?
        // For now, let's just return null (Gun clicks empty) or expand.
        // Let's simple Expand for safety:
        GameObject newObj = Instantiate(bulletPrefab);
        newObj.SetActive(false);
        pooledObjects.Add(newObj);
        return newObj;
    }
}