using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class VentPlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.6f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform flashlightMask;
    [SerializeField] private Camera followCamera;
    [SerializeField] private DialogueManager dialogueManager;

    [SerializeField] private Sprite idleFront;
    [SerializeField] private Sprite walk1Front;
    [SerializeField] private Sprite walk2Front;
    [SerializeField] private Sprite idleBack;
    [SerializeField] private Sprite walk1Back;
    [SerializeField] private Sprite walk2Back;
    [SerializeField] private Sprite idleSide;
    [SerializeField] private Sprite walk1Side;
    [SerializeField] private Sprite walk2Side;

    public bool CanMove { get; set; } = true;

    private Rigidbody2D rb;
    private float animTimer;
    private bool walkToggle;
    private Vector2 lastDir = Vector2.down;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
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
            if (AudioController.Instance != null)
                AudioController.Instance.SetFootstep(null, false);
            SetSprite(false);
            return;
        }

        Keyboard kb = Keyboard.current;
        Vector2 move = Vector2.zero;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
        }

        if (move.sqrMagnitude > 1f)
        {
            move.Normalize();
        }

        rb.linearVelocity = move * moveSpeed;

        bool moving = move != Vector2.zero;
        if (moving)
        {
            lastDir = move;
            animTimer += Time.deltaTime;
            if (animTimer >= 0.16f)
            {
                animTimer = 0f;
                walkToggle = !walkToggle;
            }
        }
        else
        {
            animTimer = 0f;
        }

        SetSprite(moving);
        var ac = AudioController.Instance;
        if (ac != null) ac.SetFootstep(ac.sfxVentStep, moving);
    }

    public System.Collections.IEnumerator Fall()
    {
        enabled = false;
        rb.simulated = false;
        Vector3 scale = transform.localScale;
        Vector3 start = transform.position;
        for (float t = 0; t < 1f; t += Time.deltaTime * 2f)
        {
            transform.position = start + Vector3.down * (t * t);
            transform.localScale = scale * (1f - t);
            yield return null;
        }
        spriteRenderer.enabled = false;
    }

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.z = flashlightMask.position.z;
        flashlightMask.position = position;

        Transform cameraTransform = followCamera.transform;
        position.z = cameraTransform.position.z;
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, position, 8f * Time.deltaTime);
    }

    private void SetSprite(bool moving)
    {
        bool side = Mathf.Abs(lastDir.x) > Mathf.Abs(lastDir.y);
        spriteRenderer.flipX = side && lastDir.x > 0f;
        if (side)
            spriteRenderer.sprite = !moving ? idleSide : walkToggle ? walk1Side : walk2Side;
        else if (lastDir.y > 0f)
            spriteRenderer.sprite = !moving ? idleBack : walkToggle ? walk1Back : walk2Back;
        else
            spriteRenderer.sprite = !moving ? idleFront : walkToggle ? walk1Front : walk2Front;
    }
}
