using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float rotationSpeedX = 0f;
    public float rotationSpeedY = 0f;
    public float rotationSpeedZ = 0f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotationSpeedX * Time.deltaTime, 0, 0, Space.Self);

        transform.Rotate(0, rotationSpeedY * Time.deltaTime, 0, Space.Self);

        transform.Rotate(0, 0, rotationSpeedZ * Time.deltaTime, Space.Self);
    }
}
