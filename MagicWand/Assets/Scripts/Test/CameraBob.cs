
using UnityEngine;

public class CameraBob : MonoBehaviour
{
    [Header("上下の揺れ幅")]
    [SerializeField] private float amplitude = 0.04f;

    [Header("揺れる速さ")]
    [SerializeField] private float frequency = 2.0f;

    private Vector3 initialPosition;
    private float timer;

    void Start()
    {
        initialPosition = transform.localPosition;
    }

    void LateUpdate()
    {
        timer += Time.deltaTime;

        float y = Mathf.Sin(timer * frequency * Mathf.PI * 2f)
                  * amplitude;

        transform.localPosition = initialPosition + Vector3.up * y;
    }
}
