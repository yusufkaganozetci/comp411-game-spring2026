using UnityEngine;

public class ParallaxInfinite : MonoBehaviour
{
    public Transform cam;
    [Range(0f, 1f)]
    public float parallaxFactor;

    private float startPosX;
    private Vector3 lastCamPos;

    void Start()
    {
        startPosX = transform.position.x;
        lastCamPos = cam.position;

        
    }

    void LateUpdate()
    {
        float delta = cam.position.x - lastCamPos.x;
        lastCamPos = cam.position;

        startPosX += delta * (1 - parallaxFactor);
        transform.position = new Vector3(startPosX, transform.position.y, transform.position.z);

        
    }
}