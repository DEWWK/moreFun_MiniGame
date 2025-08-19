using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostFloat : MonoBehaviour
{
    public float Amplitude = 0.25f;

    public float Frequency = 1.0f;

    private float baseY;

    private Transform cachedTransform;
    // Start is called before the first frame update
    void Start()
    {
        cachedTransform = transform;
        baseY = cachedTransform.localPosition.y;
    }

    // Update is called once per frame
    void Update()
    {
        float offsetY = Mathf.Sin(Time.time * Frequency * Mathf.PI * 2f) * Amplitude;

        Vector3 currentPosition = cachedTransform.localPosition;
        currentPosition.y = baseY + offsetY;

        cachedTransform.localPosition = currentPosition;
    }
}
