using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour {
    [Header("Visuals")]
    [SerializeField] private Renderer meshRenderer;
    [SerializeField] private float dissolveDuration = 0.5f;
    [SerializeField] private float creationDuration = 0.5f;

    // The optimized way to store the ID (faster than using strings every frame)
    private static readonly int DissolvePropID = Shader.PropertyToID("_DissolveStrength");

    private MaterialPropertyBlock propBlock;
    private bool isDying = false;
    private bool isCreated = false;

    private void Awake() {
        propBlock = new MaterialPropertyBlock();
    }

    private void OnEnable() {
        // RESET the visuals when respawning from the pool
        isDying = false;
        isCreated = false;

        CreateEnemy();

        // Re-enable collision if you disabled it during death and creation
        GetComponent<Collider>().enabled = true;
    }

    // Called by the Bullet
    public void TakeDamage() {
        if (isDying) return; // Prevent double-death
        StartCoroutine(DissolveRoutine());
    }

    public void CreateEnemy() {
        if(isCreated) return;
        StartCoroutine(CreationRoutine());
    }

    private IEnumerator DissolveRoutine() {
        isDying = true;

        // Optional: Disable collider so bullets pass through the dying ghost
        GetComponent<Collider>().enabled = false;

        float timer = 0f;
        while (timer < dissolveDuration) {
            timer += Time.deltaTime;

            // Calculate 0 to 1 value
            float lerp = timer / dissolveDuration;

            // Apply to the Property Block
            meshRenderer.GetPropertyBlock(propBlock);
            propBlock.SetFloat(DissolvePropID, lerp);
            meshRenderer.SetPropertyBlock(propBlock);

            yield return null; // Wait for next frame
        }

        // Animation done. NOW we return to pool.
        gameObject.SetActive(false);
    }

    private IEnumerator CreationRoutine() {
        isCreated = true;

        GetComponent<Collider>().enabled = false;

        float timer = 0f;
        while (timer < creationDuration) {
            timer += Time.deltaTime;

            float lerp = 1 - (timer / creationDuration);

            meshRenderer.GetPropertyBlock(propBlock);
            propBlock.SetFloat (DissolvePropID, lerp);
            meshRenderer.SetPropertyBlock (propBlock);

            yield return null;
        }

        gameObject.SetActive(true);
    }
}