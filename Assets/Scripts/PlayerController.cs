using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float minX = -7.5f;
    [SerializeField] private float maxX = 7.5f;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite walk1Sprite;
    [SerializeField] private Sprite walk2Sprite;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject promptPanel;
    [SerializeField] private TMP_Text interactPrompt;
    [SerializeField] private DialogueManager dialogueManager;

    public bool CanMove { get; set; } = true;

    private Rigidbody2D rb;
    private Interactable nearby;
    private float animTimer;
    private bool walkToggle;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        promptPanel.SetActive(false);
    }

    public void FaceAgnes(float x)
    {
        FaceAgnes(new Vector2(x, rb.position.y));
    }

    internal void FaceAgnes(Vector2 position)
    {
        rb.linearVelocity = Vector2.zero;
        rb.position = position;
        spriteRenderer.flipX = false;
    }

    private void OnDisable()
    {
        if (AudioController.Instance != null)
            AudioController.Instance.SetFootstep(null, false);
    }

    private void Update()
    {
        if (!CanMove || dialogueManager.IsActive || GameManager.GameplayPaused)
        {
            rb.linearVelocity = Vector2.zero;
            spriteRenderer.sprite = idleSprite;
            if (AudioController.Instance != null)
                AudioController.Instance.SetFootstep(null, false);
            promptPanel.SetActive(false);
            return;
        }

        Keyboard kb = Keyboard.current;
        float inputX = 0f;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) inputX -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) inputX += 1f;
        }

        rb.linearVelocity = new Vector2(inputX * moveSpeed, 0f);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;

        bool moving = inputX != 0f;
        if (moving)
        {
            spriteRenderer.flipX = inputX > 0f;
            animTimer += Time.deltaTime;
            if (animTimer >= 0.18f)
            {
                animTimer = 0f;
                walkToggle = !walkToggle;
            }
            spriteRenderer.sprite = walkToggle ? walk1Sprite : walk2Sprite;
        }
        else
        {
            animTimer = 0f;
            spriteRenderer.sprite = idleSprite;
        }

        var ac = AudioController.Instance;
        if (ac != null) ac.SetFootstep(ac.sfxFootstep, moving, 0.32f);

        bool showPrompt = nearby != null && nearby.CanInteract;
        promptPanel.SetActive(showPrompt);
        if (!showPrompt) return;

        interactPrompt.text = nearby.PromptText;
        if (kb != null && kb.eKey.wasPressedThisFrame)
        {
            nearby.Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Interactable item))
        {
            nearby = item;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out Interactable item) && nearby == item)
        {
            nearby = null;
        }
    }
}
