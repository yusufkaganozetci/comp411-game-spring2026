using UnityEngine;

public class ParallaxInfinite : MonoBehaviour
{
    public Transform cam;
    [Range(0f, 1f)]
    public float parallaxFactor;

    private float _startPosX;
    private Vector3 _lastCamPos;

    void Start()
    {
        _startPosX = transform.position.x;
        _lastCamPos = cam.position;
    }

    void LateUpdate()
    {
        float delta = cam.position.x - _lastCamPos.x;
        _lastCamPos = cam.position;
        _startPosX += delta * (1 - parallaxFactor);
        transform.position = new Vector3(_startPosX, transform.position.y, transform.position.z);
    }
    
}