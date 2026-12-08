using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bodyText;

    private string[] lines;
    private int index;

    public bool IsOpen => panel.activeSelf;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Begin(string speaker, string[] newLines)
    {
        if (newLines == null || newLines.Length == 0) return;
        lines = newLines;
        index = 0;
        nameText.text = speaker;
        bodyText.text = lines[0];
        panel.SetActive(true);
    }

    public void Advance()
    {
        index++;
        if (index >= lines.Length) Close();
        else bodyText.text = lines[index];
    }

    public void Close() => panel.SetActive(false);
}