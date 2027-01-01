using UnityEngine;

// These are interactibles that will go into inventory
public class Collectible : Interactible
{
    [Header("Display")]
    [SerializeField] protected string displayName;
    public string DisplayName => displayName;
    [Tooltip("Can be used as fallbacks for other scripts")]
    [SerializeField] protected Sprite sprite;
    public Sprite Sprite => sprite;
    [SerializeField] protected bool collectable;
    public bool Collectable => collectable;
    [SerializeField] private bool deactivateUponCollected = true;

    // Called upon being interacted by interactor.
    public override void Interact()
    {
        Collect();
    }

    public virtual void Collect()
    {
        if (LevelInventory.Instance != null) LevelInventory.Instance.Collect(this);
    }

    // Only called when a Collect() is successful
    public virtual void OnCollect()
    {
        Debug.Log($"[Collectible] Collected {(displayName.Length > 0 ? displayName : gameObject.name)}");
        if (deactivateUponCollected) gameObject.SetActive(false);
    }
}
