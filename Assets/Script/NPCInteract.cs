using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Put on an NPC. When the player is within range, press E to talk.
public class NPCInteract : MonoBehaviour
{
    [SerializeField] DialogueData dialogue;
    [SerializeField] float range = 1.8f;

    [Header("Optional choice after the dialogue")]
    [SerializeField] bool askChoice = true;
    [SerializeField] string leftChoice = "Yes";
    [SerializeField] string rightChoice = "No";
    [SerializeField] DialogueData leftReply;
    [SerializeField] DialogueData rightReply;

    [Header("Optional")]
    [SerializeField] TMP_Text prompt;          // "Press E to talk"

    Transform player;
    int lastClosedFrame = -10;

    void Start()
    {
        var mover = FindAnyObjectByType<PlayerMovement3D>();
        if (mover) player = mover.transform;
        if (prompt) prompt.gameObject.SetActive(false);
    }

    void Update()
    {
        bool busy = PlayerMovement3D.InputBlocked;
        bool near = player && Vector3.Distance(player.position, transform.position) <= range;

        if (prompt) prompt.gameObject.SetActive(near && !busy);

        var kb = Keyboard.current;
        if (near && !busy && Time.frameCount > lastClosedFrame + 1 && kb != null && kb.eKey.wasPressedThisFrame)
            Talk();
    }

    void Talk()
    {
        if (DialogueUI.Instance == null) { Debug.LogWarning("No DialogueUI in scene"); return; }
        DialogueUI.Instance.Play(dialogue, () =>
        {
            if (askChoice && ChoiceUI.Instance != null)
                ChoiceUI.Instance.Show(leftChoice, rightChoice, pick =>
                    DialogueUI.Instance.Play(pick == 0 ? leftReply : rightReply, MarkClosed));
            else
                MarkClosed();
        });
    }

    void MarkClosed() => lastClosedFrame = Time.frameCount;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
