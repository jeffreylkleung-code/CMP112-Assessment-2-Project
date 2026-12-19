using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform followObject;
    public float CameraPosZ;

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(followObject.position.x, followObject.position.y, CameraPosZ);
    }
}
