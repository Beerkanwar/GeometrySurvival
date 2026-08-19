using UnityEngine;

public class EnemyAI : MonoBehaviour {
    [SerializeField] private float speed = 3f;
    [SerializeField] private float stopDistance = 1.2f; // Keep distance from player
    [SerializeField] private float turnSpeed = 10f;     // How fast we turn

    private Transform playerTransform;
    private Rigidbody rb;

    private const string PlayerTag = "Player";

    private void OnDrawGizmos() {
        Gizmos.color = Color.magenta;
        Gizmos.DrawRay(transform.position, transform.forward * 2);
    }

    private void Awake() {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable() {
        GameObject playerGO = GameObject.FindGameObjectWithTag(PlayerTag);
        if (playerGO) playerTransform = playerGO.transform;
    }

    private void FixedUpdate() {
        if (playerTransform == null) return;

        // 1. Get RAW direction (Logic Fix)
        Vector3 rawDirection = playerTransform.position - transform.position;

        // 2. Flatten Y (prevents looking at floor/sky)
        rawDirection.y = 0;

        // 3. Distance Check
        float distance = rawDirection.magnitude;

        // Only move if we are far enough away
        if (distance > stopDistance) {
            // Normalize NOW, after we checked distance
            Vector3 moveDir = rawDirection.normalized;
            rb.linearVelocity = moveDir * speed;
        } else {
            rb.linearVelocity = Vector3.zero; // Stop properly
        }

        // 4. Rotation Fix: Smoothly rotate instead of snapping
        if (rawDirection != Vector3.zero) {
            Quaternion targetRotation = Quaternion.LookRotation(rawDirection);
            // Slerp = Spherical Linear Interpolation (Smooth rotation)
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime);
        }
    }
}
