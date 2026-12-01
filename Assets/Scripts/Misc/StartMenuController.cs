using UnityEngine;

public class StartMenuController : MonoBehaviour
{
    public void OnStartClick()
    {
        global::SceneManager.LoadScene("Overworld");
    }

    public void OnQuitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
