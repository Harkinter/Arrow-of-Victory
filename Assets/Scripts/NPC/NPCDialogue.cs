using UnityEngine;
using UnityEngine.InputSystem; // Input System package

public class NPCDialogue : MonoBehaviour
{
    [SerializeField] private string npcName = "Villager";
    [TextArea(2, 4)]
    [SerializeField] private string[] lines;
    [SerializeField] private GameObject promptIcon; // optional "Press E" world-space object

    private bool playerInRange;

    private void Start()
    {
        if (promptIcon) promptIcon.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
            Debug.Log("E pressed. playerInRange = " + playerInRange);

        if (!playerInRange) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (DialogueUI.Instance.IsOpen) DialogueUI.Instance.Advance();
            else DialogueUI.Instance.Begin(npcName, lines);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.name + " (tag: " + other.tag + ")");
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        if (promptIcon) promptIcon.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        if (promptIcon) promptIcon.SetActive(false);
        DialogueUI.Instance.Close(); // close if the player walks away
    }
}