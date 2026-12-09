using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    float y;

    void Start()
    {
        y = transform.position.y;
    }

    void LateUpdate()
    {
        transform.position = new Vector3(player.position.x, y, -10);
    }
}