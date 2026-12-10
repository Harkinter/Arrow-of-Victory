using UnityEngine;

[AddComponentMenu("UI/Start Menu Controller")]
public class StartMenuController : MonoBehaviour
{
    [TextArea(4, 12)]
    public string credits = "Credits\n\n" +
                            "Aro Siiri\n" +
                            "Greijus Jere\n" +
                            "Puhakainen Peter\n" +
                            "Rikkonen Eemeli\n" +
                            "Salo Lassi\n";

    private bool _creditsOpen;
    private Vector2 _creditsScrollPosition;
    private GUIStyle _creditsLabelStyle;
    private GUIStyle _creditsTitleStyle;

    /// <summary>
    /// Called when the "Start" button is clicked in the start menu.
    /// </summary>
    public void OnStartClick()
    {
        global::SceneManager.LoadScene("Overworld");
    }

    /// <summary>
    /// Called when the "Credits" button is clicked in the start menu.
    /// </summary>
    public void OnCreditsClick()
    {
        _creditsOpen = true;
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

    private void OnGUI()
    {
        if (!_creditsOpen)
        {
            return;
        }

        if (_creditsLabelStyle == null)
        {
            _creditsLabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                wordWrap = true
            };
            _creditsTitleStyle = new GUIStyle(_creditsLabelStyle)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };
        }

        float width = Mathf.Min(600, Mathf.Max(0, Screen.width - 32));
        float height = Mathf.Min(500, Mathf.Max(0, Screen.height - 32));
        GUILayout.BeginArea(
            new Rect((Screen.width - width) / 2, (Screen.height - height) / 2, width, height),
            GUI.skin.window);
        GUILayout.BeginHorizontal();
        GUILayout.Label("Credits", _creditsTitleStyle);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Close", GUILayout.Width(100), GUILayout.Height(36)))
        {
            _creditsOpen = false;
        }
        GUILayout.EndHorizontal();
        _creditsScrollPosition = GUILayout.BeginScrollView(_creditsScrollPosition);
        GUILayout.Label(credits, _creditsLabelStyle);
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }
}
