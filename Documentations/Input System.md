Unity and many projects before uses `Keyboard` / `Input` classes to get key presses.\
But we should not use that, we will be using the newer `InputSystem` instead.

# InputActionAsset
This is a single file `InputSystem_Actions` located directly under `Assets/`.\
This project should NOT have more than 1 Input action asset, for easier management.

An `InputActionAsset` contains many `InputActionMap`, each then contains many `InputAction`.

### Standards
- `InputActionAsset`: Only 1 of this file should be present
- `InputActionMap`: Differentiated with **use case**
    > For example: `MemoryWorld` contains InputActions (keys) used to control player in memory world\
    > `UI` map contains those used to navigate an active UI (Setting Panels etc.)
- `InputAction`: Contains 1 or more key, returns a set type
    > For example: `MemoryWorld` - `Movement` action returns `Vector2`, used to move the player around

# Advantages over the legacy system
### Centralized Management
A single asset contains all the key that will be used in different scripts, making it much easier and cleaner to change around.

### Easier Expansion
We can easily add a new action, or a new map in the Unity Inspector window.

### Easier Future Support
We can link multiple keybinds to a single input action => Adding support for controller / assistive input devices will be much less troublesome.

### Easier References
You don't need to serializeField an InputActionAsset in a script => find the map with name => find the action with map => drag the asset into the slot in Unity inspector anymore! 

# How to Use InputActionAsset in Script

First, if you haven't already, tick the `Generate C# Class` box in the `InputActionAsset` in Unity Inspector.\
Output the generated script to `Assets/Scripts/PlayerInputSystem.cs`.

### What is this?
This provides a one-stop place for all C# script to reference the input actions.

### How to use the new PlayerInputSystem.cs?
Script Snippets:
```C#
// E.g. Using a simplified PlayerController.cs
// Check for player running 

private PlayerInputSystem playerInputSystem; // Create a local instance for reference 
private InputAction runningActionInput; // The input action to read

void Awake() {
    // Create a new instance of the keybinds;
    playerInputSystem = new PlayerInputSystem();
    // This is where this method comes in handy
    // You can directly reference the actions in this way
    // Fetch the running action from the InputSystem 
    runningActionInput = playerInputSystem.MemoryWorld.Sprint; // ActionMap "MemoryWorld" - Action "Sprint"
}

// Enable the entire action map "MemoryWorld"
void OnEnable()
{
    playerInputSystem.MemoryWorld.Enable();
}

// Disable them (or else will cause memory leak!)
void OnDisable()
{
    playerInputSystem.MemoryWorld.Disable();
}

// Then however ways to use the input action is the same...
void Update() {
    bool isRunning = runningActionInput.IsPressed(); 
}

```

Alternatively, this might be a more performance-friendly option, you can enable / disable only the used InputActions:
```C#
// In place of the OnEnable / OnDisable above
void OnEnable() => runningActionInput.Enable();
void OnDisable() => runningActionInput.Disable();
```
Idk how performance-impactful this is, you can just enable the entire action map if you find it troublesome to enable every used actions. (Thats why you group InputActions based on **use case**!)
