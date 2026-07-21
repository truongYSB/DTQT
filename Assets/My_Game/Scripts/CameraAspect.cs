using UnityEngine;

public class CameraAspect : MonoBehaviour
{
    public Camera cam;
    public float width;
    public float height;

    void Start()
    {
        cam.aspect = width / height;
    }
}