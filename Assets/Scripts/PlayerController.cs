using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public GameObject laserPrefab;
    public Transform firePoint;
    public AudioClip laserSound;
    private AudioSource audioSource;

    private float minX, maxX, minY, maxY;
    [Tooltip("Khoảng cách an toàn")]
    public float padding = 0.6f;

    private bool isDead = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        CalculateScreenBounds();
    }

    void CalculateScreenBounds()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            minY = -mainCamera.orthographicSize + padding;
            maxY = mainCamera.orthographicSize - padding;

            float screenWidth = mainCamera.orthographicSize * mainCamera.aspect;
            minX = -screenWidth + padding;
            maxX = screenWidth - padding;
        }
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = new Vector3(moveX, moveY, 0).normalized;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;

        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, minX, maxX),
            Mathf.Clamp(transform.position.y, minY, maxY),
            0
        );

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Instantiate(laserPrefab, firePoint.position, laserPrefab.transform.rotation);
        if (audioSource != null && laserSound != null)
        {
                audioSource.PlayOneShot(laserSound);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Star"))
        {
            GameManager.Instance.AddScore(10);  
            Destroy(collision.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Asteroid"))
        {
            isDead = true;
            GameManager.Instance.LoadScene("EndGame"); 
        }
    }
}