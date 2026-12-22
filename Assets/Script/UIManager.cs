using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
   
    public void OnPlayGameButton()
    {
        SceneManager.LoadScene("Room1");
    }

    public void onViewRoomButton()
    {
        SceneManager.LoadScene("Rooms");
    }
    public void OnViewControlsButton()
    {
        SceneManager.LoadScene("Controls");
    }

    public void OnBackButton()
    {
        SceneManager.LoadScene("MenuScene");
    }

    public void OnExitGameButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}