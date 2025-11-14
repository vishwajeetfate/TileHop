using UnityEngine;

public class RotateLight : MonoBehaviour
{
    [Tooltip("Rotation speed in degrees per second")]
    public float speed = 2f;

    [Tooltip("Axis to rotate around (usually Y)")]
    public Vector3 axis = Vector3.up;

    void Update()
    {
        transform.Rotate(axis * speed * Time.deltaTime, Space.World);
    }
}
