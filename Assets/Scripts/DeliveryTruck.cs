using System.Collections;
using UnityEngine;

public sealed class DeliveryTruck : MonoBehaviour
{
    [SerializeField] private Transform body;
    [SerializeField] private Transform frontWheel;
    [SerializeField] private Transform rearWheel;

    private const float TireRadius = 0.74f;

    public IEnumerator Drive(float distance, float duration, bool arriving)
    {
        Vector3 start = transform.position;
        if (arriving) start.x -= distance;

        Vector3 rest = body.localPosition;
        float radius = TireRadius * transform.lossyScale.x;
        float elapsed = 0;
        while (true)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            float travel = distance * (arriving ? t * (2f - t) : t * t);
            transform.position = start + Vector3.right * travel;
            float angle = travel / radius;
            frontWheel.localRotation = rearWheel.localRotation =
                Quaternion.Euler(0, 0, -angle * Mathf.Rad2Deg);

            float load = Mathf.Sin(Mathf.PI * t);
            body.localPosition = rest + Vector3.up * (0.036f * load * Mathf.Sin(angle * 1.7f));
            body.localRotation = Quaternion.Euler(0, 0, (arriving ? -0.75f : 0.75f) * load);
            if (t >= 1f) break;
            yield return null;
            elapsed += Time.deltaTime;
        }
        body.localPosition = rest;
        body.localRotation = Quaternion.identity;
    }
}
