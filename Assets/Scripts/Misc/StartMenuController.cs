using UnityEngine;

[AddComponentMenu("UI/Start Menu Controller")]
public class StartMenuController : MonoBehaviour
{
    /// <summary>
    /// Called when the "Start" button is clicked in the start menu.
    /// </summary>
    public void OnStartClick()
    {
        global::SceneManager.LoadScene("Overworld");
    }

    /// <summary>
    /// Called when the "Quit" button is clicked in the start menu.
    /// </summary>
    public void OnQuitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
