using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public Transform player; // Attach player object so they stop moving
    public Transform winCanvas;// attach win canvas object so they can click the menu
    public Transform overlayCanvas; // disable the cooldown and hp gui
    public string mainMenuName; // scene name for main menu
    Scene activeScene;

    private void Start()
    {
        activeScene = SceneManager.GetActiveScene();
    }


    public void activeWinScreen()
    { 
        player.gameObject.SetActive(false);
        overlayCanvas.gameObject.SetActive(false);  
        winCanvas.gameObject.SetActive(true);
    }

    // called by win screen replay button
    public void replayGame()
    {
        SceneManager.LoadScene(activeScene.name);
    }

    // called by win screen main menu button
    public void mainMenu()
    {
        SceneManager.LoadScene("Main Menu");

    }




}
