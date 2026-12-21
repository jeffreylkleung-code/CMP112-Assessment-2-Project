using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private string enterScene; // Scene name

    public void Play()
    {
        SceneManager.LoadScene(enterScene);
    }
}
