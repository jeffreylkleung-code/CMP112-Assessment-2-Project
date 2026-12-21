using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private string enterScene;

    public void Play()
    {
        SceneManager.LoadScene("Testing Plane");
    }
}
