using UnityEngine;

public class CookiePickup : MonoBehaviour
{
    [SerializeField] private string cookieId;

    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasCookie(cookieId))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.CollectCookie(cookieId);

        gameObject.SetActive(false);
    }
}
