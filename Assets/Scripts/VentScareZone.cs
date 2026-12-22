using System.Collections;
using UnityEngine;

public class VentScareZone : MonoBehaviour
{
    [SerializeField] private GameObject shadowVisual;
    [SerializeField] private UIController uiController;

    private bool triggered;

    private void Awake()
    {
        shadowVisual.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player"))
        {
            return;
        }

        triggered = true;
        StartCoroutine(ScareRoutine());
    }

    private IEnumerator ScareRoutine()
    {
        if (AudioController.Instance != null)
        {
            AudioController.Instance.PlaySfx(AudioController.Instance.sfxVentOpen);
            yield return new WaitForSeconds(0.3f);
        }

        uiController.TriggerFlicker(0.35f);

        shadowVisual.SetActive(true);
        Vector3 start = shadowVisual.transform.position;
        for (float t = 0; t < 1f; t += Time.deltaTime * 2.5f)
        {
            shadowVisual.transform.position = start + Vector3.left * (1.45f * t);
            yield return null;
        }
        shadowVisual.SetActive(false);
    }
}
