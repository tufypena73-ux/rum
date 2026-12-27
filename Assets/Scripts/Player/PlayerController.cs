using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float laneWidth = 1.5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float groundDrag = 0f;
    [SerializeField] private float airDrag = 1f;
    [SerializeField] private float slideDuration = 0.6f;

    private Rigidbody rb;
    private BoxCollider box;
    private int currentLane = 1; // 0 = left, 1 = center, 2 = right
    private bool isGrounded;
    private bool isSliding;
    private float slideTimer;
    private Vector3 originalColliderSize;
    private Vector3 originalColliderCenter;
    private Animator animator;

    public float ForwardSpeed => rb != null ? rb.linearVelocity.z : 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        box = GetComponent<BoxCollider>();
        originalColliderSize = box.size;
        originalColliderCenter = box.center;
        CharacterVisual visual = GetComponentInChildren<CharacterVisual>(true);
        if (visual != null)
        {
            visual.EnsureBuilt();
            animator = visual.Animator;
        }

        // Without friction the ground and obstacle edges do not slow the player down.
        box.material = new PhysicsMaterial("PlayerNoFriction")
        {
            dynamicFriction = 0f,
            staticFriction = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum
        };
    }

    private void Update()
    {
        if (!gameManager.IsGameActive()) return;

        isGrounded = CheckGrounded();
        HandleInput();
        rb.linearDamping = isGrounded ? groundDrag : airDrag;
        UpdateSlide();
    }

    private void FixedUpdate()
    {
        if (!gameManager.IsGameActive()) return;

        float targetX = (currentLane - 1) * laneWidth;
        float maxSideSpeed = moveSpeed * 2f;
        float sideSpeed = Mathf.Clamp((targetX - rb.position.x) / Time.fixedDeltaTime, -maxSideSpeed, maxSideSpeed);
        rb.linearVelocity = new Vector3(sideSpeed, rb.linearVelocity.y, moveSpeed);
    }

    private bool CheckGrounded()
    {
        if (rb.linearVelocity.y > 0.1f) return false;

        Bounds bounds = box.bounds;
        return Physics.Raycast(bounds.center, Vector3.down, out RaycastHit hit,
                   bounds.extents.y + 0.1f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
               && hit.collider.CompareTag("Ground");
    }

    private void HandleInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
        {
            currentLane = Mathf.Max(currentLane - 1, 0);
        }
        if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
        {
            currentLane = Mathf.Min(currentLane + 1, 2);
        }
        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            Jump();
        }
        if ((keyboard.leftCtrlKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) && isGrounded && !isSliding)
        {
            StartSlide();
        }
    }

    private void Jump()
    {
        if (isSliding) EndSlide();
        if (animator != null) animator.SetTrigger("Jump");
        rb.linearDamping = airDrag;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = 0f;
        box.size = new Vector3(originalColliderSize.x, originalColliderSize.y * 0.5f, originalColliderSize.z);
        box.center = originalColliderCenter + Vector3.down * (originalColliderSize.y * 0.25f);
        if (animator != null) animator.SetBool("Sliding", true);
    }

    private void EndSlide()
    {
        isSliding = false;
        box.size = originalColliderSize;
        box.center = originalColliderCenter;
        if (animator != null) animator.SetBool("Sliding", false);
    }

    private void UpdateSlide()
    {
        if (!isSliding) return;
        slideTimer += Time.deltaTime;
        if (slideTimer >= slideDuration) EndSlide();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!gameManager.IsGameActive() || !collision.gameObject.CompareTag("Obstacle")) return;

        if (isSliding)
        {
            DestroyObstacle(collision);
            gameManager.AddScore(25);
        }
        else if (gameManager.HasShield())
        {
            DestroyObstacle(collision);
            gameManager.RemoveShield();
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
            gameManager.GameOver();
        }
    }

    private void DestroyObstacle(Collision collision)
    {
        collision.collider.enabled = false;
        Destroy(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!gameManager.IsGameActive()) return;

        if (other.CompareTag("Coin"))
        {
            other.enabled = false;
            gameManager.CollectCoin();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("PowerUp"))
        {
            other.enabled = false;
            gameManager.ActivateShield();
            Destroy(other.gameObject);
        }
    }
}
