using UnityEngine;

public class VentFan : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 85f;

    private void Update()
    {
        transform.Rotate(0f, 0f, degreesPerSecond * Time.deltaTime);
    }
}
