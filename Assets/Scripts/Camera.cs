using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // The player's transform
    public float smoothSpeed = 2f; // The smoothness of the camera follow
    public float yOffset; // The offset from the player

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, -10f);
            transform.position = Vector3.Slerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        }
    }
}