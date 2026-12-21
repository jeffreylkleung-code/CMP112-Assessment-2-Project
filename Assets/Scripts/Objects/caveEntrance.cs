using Unity.VisualScripting;
using UnityEngine;

public class caveEntrance : MonoBehaviour
{
    [SerializeField] public Transform cave; // attach the cave object
    [SerializeField] public string targetTag; // player tag
    [SerializeField] public Transform menuController; // attach the menu controller
    
    // if player walk in entrance activate the win screen
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag(targetTag))
        {
            Debug.Log("Player won");
            menuController.GetComponent<MenuController>().activeWinScreen();
        }
    }

}
