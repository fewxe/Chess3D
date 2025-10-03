using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    public void QuitGame()
    {
        SceneManager.LoadScene("Menu");
    }
}
