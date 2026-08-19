using UnityEngine;
using System.Collections;

public class PooledObject : MonoBehaviour {
    [SerializeField] private float lifeTime = 2f;

    private float timer;

    private const string EnemyTag = "Enemy";

    private void OnEnable() {
        timer = 0;
    }

    private void Update() {
        // 1. Move the bullet (Simulating your previous physics work)
        transform.Translate(Vector3.forward * 10 * Time.deltaTime);

        // 2. Handle the "Death" Logic manually
        timer += Time.deltaTime;
        if (timer >= lifeTime) {
            ReturnToPool();
        }
    }

    private void OnCollisionEnter(Collision collision) {
        if(collision.rigidbody != null && collision.rigidbody.CompareTag(EnemyTag)) {
            // 1. Try to find the Health script
            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();

            // 2. If it exists, tell it to die gracefully
            if (enemyHealth != null) {
                enemyHealth.TakeDamage();
            } else {
                // Fallback (if you forgot the script)
                collision.gameObject.SetActive(false);
            }

            ReturnToPool();
        }
    }

    private void ReturnToPool() {
        // Instead of Destroy(gameObject), we just hide it.
        // later, the Pool Manager will "find" this hidden object and reuse it.
        gameObject.SetActive(false);
    }
}