using UnityEngine;

public class PlayerController : MonoBehaviour {
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private LayerMask groundLayer; // Assign "Ground" here!
    [Header("Combat Settings")]
    [SerializeField] private Transform muzzlePoint; // Drag "Muzzle" here
    [SerializeField] private float fireRate = 0.1f;

    private PlayerInputActions playerInputActions;
    private Rigidbody rb;
    private Camera mainCam;
    private float nextFireTime;

    private void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * 2);
    }

    private void Awake() {
        rb = GetComponent<Rigidbody>();
        mainCam = Camera.main;
        playerInputActions = new();
    }

    private void OnEnable() {
        playerInputActions.Enable();
    }

    private void OnDisable() {
        playerInputActions.Disable();
    }

    private void Update() {
        HandleRotation();
        HandleShooting();
    }

    private void FixedUpdate() {
        HandleMovement();
    }

    private void HandleMovement() {
        // Standard WASD input
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>();

        // Create a direction vector (Normalized so diagonals aren't faster)
        Vector3 moveDir = Vector3.ClampMagnitude(new Vector3(inputVector.x, 0, inputVector.y), 1f);

        // Apply Velocity directly for snappy response
        rb.linearVelocity = moveDir * moveSpeed;
    }

    private void HandleRotation() {
        // Create a Ray from the camera to the mouse cursor
        Ray mousePosRay = mainCam.ScreenPointToRay(playerInputActions.Player.See.ReadValue<Vector2>());

        // Raycast against the "groundLayer"
        RaycastHit hitInfo;
        bool rayHit = Physics.Raycast(mousePosRay, out hitInfo, Mathf.Infinity, groundLayer);

        // If we hit the ground move the player to face the cursor
        if (rayHit) {
            Vector3 hitPoint = hitInfo.point;
            Vector3 playerPosition = transform.position;
            Vector3 dir = hitPoint - playerPosition;
            dir.y = 0;
            transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    private void HandleShooting() {
        // 1. Read Input (Use playerInputActions.Player.Fire.IsPressed())
        bool isFiring = playerInputActions.Player.Fire.IsPressed();

        // 2. Check Time
        if (isFiring && Time.time >= nextFireTime) {
            GameObject bulletGameObject = ObjectPool.Instance.GetPooledObject();

            // Safety Check: Did we actually get a bullet?
            if (bulletGameObject != null) {
                bulletGameObject.transform.position = muzzlePoint.position;
                bulletGameObject.transform.rotation = muzzlePoint.rotation;
                // Fire the bullet
                bulletGameObject.SetActive(true);
            }

            // 6. Reset Timer
            nextFireTime = Time.time + fireRate;
        }
    }
}
