using Unity.VisualScripting;
using UnityEngine;

public class PointArrowController : MonoBehaviour
{
    public Transform followObject;
    PlayerController player;

    public Transform arrow;
    public float offset; // offset from follow object and the arrow

    private void Start()
    {
        player = followObject.GetComponent<PlayerController>();
        arrow.position = new Vector3(arrow.position.x, arrow.position.y+offset, arrow.position.z); 
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, player.getMousePosAngle()-90);
        transform.position = new Vector3(followObject.position.x, followObject.position.y, -2);
        
    }
}
