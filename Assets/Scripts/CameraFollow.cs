using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform target;
    public Vector3 offset = new Vector3(0f, 0f, -10f);
    public float smoothTime = 0.25f;

    private Vector3 _velocity = Vector3.zero;
    private float _initialY; 

    void Start()
    {
        _initialY = transform.position.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        float targetX = target.position.x + offset.x;
        Vector3 targetPosition = new Vector3(targetX, _initialY, offset.z);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, smoothTime);
    }
}