using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScene : MonoBehaviour
{
    public Button btnStart;
    public Button btnQuit;
    private void Awake()
    {
        btnStart.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("playing");
        });
        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
