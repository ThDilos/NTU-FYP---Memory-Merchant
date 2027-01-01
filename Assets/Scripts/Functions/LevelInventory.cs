using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

/*
    LevelInventory
    * Only used in Memory World Scenes
    - Stores the Memory Echo and Memory Fragment collected in a memory world
    - Initialize the Memory Echo Slots based on Available Slot Count
*/
public class LevelInventory : MonoBehaviour
{
    public int EchoSlotCount => Mathf.Clamp(echoSlotCount, 1, 3);
    public event Action EchoCapacityChanged;
    public event Action EchoInventoryChanged;

    // Runtime vars
    private int echoSlotCount = 1; // At least 1 slot
    public List<MemoryEcho> memoryEchoes = new List<MemoryEcho>(); 
    public List<MemoryFragment> memoryFragments = new List<MemoryFragment>();

    public static LevelInventory Instance { get; private set; }
    void Awake()
    {
        Instance = this;
        echoSlotCount = TutorialRewardBridge.PlayableEchoCapacity;
    }


    // By Right, these two events will not occur since:
    // We can only increase echo slot count in the shop, and not in a memory world.
    // Commented out for now. 
    /*
    private void OnEnable() => TutorialRewardBridge.Changed += RefreshPurchasedCapacity;
    private void OnDisable() => TutorialRewardBridge.Changed -= RefreshPurchasedCapacity;
    private void RefreshPurchasedCapacity() => Initialize(TutorialRewardBridge.PlayableEchoCapacity);
    */

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void Initialize(int echoSlotCount)
    {
        int capacity = Mathf.Clamp(echoSlotCount, 1, 3);
        if (this.echoSlotCount == capacity) return;
        this.echoSlotCount = capacity;

        // If echoes count > capacity, keep remove the first echo
        while (memoryEchoes.Count > capacity) memoryEchoes.RemoveAt(0);

        // Update Manual Visuals and Echo Display when slot count changed
        EchoCapacityChanged?.Invoke();
        EchoInventoryChanged?.Invoke();
    }

    // Slot indexes are zero-based; unavailable and empty slots have no Echo.
    public MemoryEcho GetEchoInSlot(int slotIndex) => slotIndex >= 0 && slotIndex < EchoSlotCount &&
        slotIndex < memoryEchoes.Count ? memoryEchoes[slotIndex] : null;

    public bool RemoveEcho(MemoryEcho echo)
    {
        if (echo == null || !memoryEchoes.Remove(echo)) return false;
        EchoInventoryChanged?.Invoke();
        return true;
    }

    public void Collect(Collectible collectible)
    {
        if (collectible == null) return;
        
        if (collectible is MemoryEcho echo)
        {
            if (memoryEchoes.Contains(echo)) return;
            if (memoryEchoes.Count >= EchoSlotCount)
            {
                // At this stage, remove the first echo. Later can introduce replace function
                memoryEchoes.RemoveAt(0);
            }
            memoryEchoes.Add(echo);
            EchoInventoryChanged?.Invoke();
            TutorialMemoryState.Instance.CaptureEcho(echo); // Require Rewrite. Too many stuff depends on it
        }
        else if (collectible is MemoryFragment fragment)
        {
            // Alternatively, add text "You have already collected this"
            if (memoryFragments.Contains(fragment)) {
                Debug.LogError($"[Level Inventory] Fragment {fragment.name} has already being collected.");
                return;
            }

            memoryFragments.Add(fragment);
        }

        collectible.OnCollect();
    }
}
