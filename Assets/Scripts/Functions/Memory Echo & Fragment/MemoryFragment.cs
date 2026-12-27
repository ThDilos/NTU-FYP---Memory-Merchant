using UnityEngine;

public class MemoryFragment : Collectible
{
    [Header("Memory Fragment Index, keep this value unique in this scene")]
    [SerializeField] public int fragmentIndex; // Currently only used by TutorialMemoryState

    // Adding to the LevelInventory is already handled in Parent Class - Collect()
    public override void OnCollect()
    {
        base.OnCollect();
        MemoryCollectionEffects.FragmentCollected(transform);
    }
}
