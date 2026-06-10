using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Tooltip("Rotation speed of the collectible (deg/frame).")]
    public float rotationSpeed = .5f;
    [Tooltip("Maximum distance the collectible moves above and below its starting position.")]
    public float bobHeight = 0.25f;
    [Tooltip("Number of complete up-and-down movements per second.")]
    public float bobSpeed = 1f;

    public GameObject onCollectEffect;
    public AudioClip onCollectSFX;

    private Vector3 startingPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, rotationSpeed, 0f);

        // Bobbing animation
        float verticalOffset = Mathf.Sin(Time.time * bobSpeed * Mathf.PI * 2f) * bobHeight;
        transform.localPosition = startingPosition + Vector3.up * verticalOffset;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 collectPosition = transform.position;

            // Instantiate the particle effect
            if (onCollectEffect != null)
            {
                Instantiate(onCollectEffect, collectPosition, transform.rotation);
            }

            // Play collect SFX
            if (onCollectSFX != null)
            {
                AudioSource.PlayClipAtPoint(onCollectSFX, collectPosition);
            }

            // Destroy the collectible after effects have been started elsewhere
            Destroy(gameObject);
        }
    }
}
