using Unity.VisualScripting;
using UnityEngine;

public class TutorialMemoryFragment : MemoryFragment
{
    [SerializeField] private TutorialMemoryState state;

    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private string nodeName;

    public override void OnCollect()
    {
        base.OnCollect();

        state.CollectFragment(fragmentIndex);

        if (state != null) state.QueueFragmentGuidance(fragmentIndex, nodeName, dialogueManager);
        else if (dialogueManager != null && !string.IsNullOrWhiteSpace(nodeName))
            dialogueManager.StartDialogue(nodeName);
    }
}
