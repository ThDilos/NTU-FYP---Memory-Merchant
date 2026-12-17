**Technical Documentation - Scripts** 
# Overview
This file records each script.

New script should follow the guideline defined below:

1. Script needs to be placed under adequate directory.
    ```
    General Structure:
    ./Assets/Scripts
            |__{..General Function}
                |__{..Individual Scripts}
                |__{..Optional Subdirectories}
                    |__{..Scripts Grouped by Functions}

    E.g.
    ./Assets/Scripts
            |__Functions
                |__Reconstruction
                    |__FragmentInput.cs
                    |__ReconstructionData.cs
                    |__ReconstructionManager.cs
                    |__ReconstructionSlot.cs
    ```
2. **Script should avoid including hard-coded commands that can and should be done in the Unity Editor (with SerializeField etc.)**\
    This is to ensure the Reusability, Customizability and Readability of the scripts.\
    E.g. `Image frame = Panel("Echo_Slot_" + (index + 1), parent, new Color(0.68f, 0.43f, 0.18f));`.\
    Color is **fixed** in the code instead of being adjusted using Unity Editor / Defined in the Sprite.

3. remember to add new script entry into this file specifying their functions.\
    If the project grows too big, consider splitting this file into multiple portions.


# Directories & Definitions
New directory definitions may be added to improve grouping, this is a suggestion.

[TO BE COMPLETED]

### Directory Explanations
- [Functions](#functions): A generic directory, containing a lump of functions that achieve something together
- [Interfaces](#interfaces): Interfaces that are meant to be implemented
- [Level](#level) Specific: Scripts that only serve a certain level, and are usually unusable in other levels. For scalability reason, they should be as few as possible.
- [Player](#player): Scripts that entirely or mostly focus / depends on the `Player GameObject`.
- [UI](#ui): Script that is used to handle UI functionalities.
- [Utils](#utils): Scripts that are not attached to a GameObject, but contain static methods called by other scripts. (Like a toolbox)
- [Misc](#misc): Other scripts

## Functions
#### AudioManager.cs
Handles all Audio (SFX, BGM) within the entire game
#### CameraFollow2D.cs
Handle the Main Camera's focus & more
#### GameController.cs
#### LevelInventory.cs
Stores `MemoryEcho` and `MemoryFragment` collected within a Memory World
#### LevelManager.cs
Handles the progress of a level, currently not in use.
#### MinigamePlaceholderController.cs
#### SceneReturnState.cs
Records the last level that the player left from. Will be used for the Continue function? Currently used in `ProgressDialogueManager.cs`

### Functions\Dialogue
#### AdjustableDialogueTypewriter.cs
#### CameraShift.cs
#### CameraShiftLineObserver.cs
#### CharacterImage.cs
#### DialogueAdvanceSurface.cs
#### DialogueBehaviour.cs
#### DialogueChoiceFocus.cs
#### DialogueControlsInstaller.cs
#### DialogueHistory.cs
#### DialogueManager.cs
#### FadeOverlay.cs
#### InteractableDialogue.cs
#### ProgressDIalogueManager.cs
#### PrologueAmbientEffects.cs
#### PrologueCharacterStates.cs
#### PrologueCutsceneController.cs
#### PrologueCutsceneLibrary.cs

### Functions\Memory Echo & Fragment
#### EchoReplayVisual.cs
#### MemoryCollectionEffects.cs
#### MemoryEcho.cs
Provide functionality of a MemoryEcho
#### MemoryFragment.cs
Provide functionality of a MemoryFragment

### Functions\Memory World
#### MemoryWorldAmbientFog.cs
#### MemoryWorldEntryEffect.cs
#### MemoryWorldHUDGuidance.cs
#### MemoryWorldObjectives.cs
#### MemoryWorldSettingsController.cs

### Puzzle\PhotoPuzzle
#### PhotoPuzzleLooseGroups.cs
#### PhotoPuzzlePiece.cs
#### PhotoPuzzleRound.cs
#### PhotoPuzzleSlot.cs

### Functions\Reconstruction
#### FragmentInput.cs
#### ReconstructionData.cs
#### ReconstructionDropSlot.cs
#### ReconstructionManager.cs
#### ReconstructionSlot.cs
#### ReconstructionWordDrag.cs
#### SentenceReconstruction.cs

### Story
[YARN SCRIPTS]

## Interfaces
#### Collectible.cs
Also a `Interactible`. Anything that can be collected by the player
#### Interactible
Any Collider that can be interacted with `Interactor.cs`

## Level Specific
### Level Specific\Tutorial Level
#### KeyEchoSequence.cs
#### StudyEntryTrigger.cs
#### TutorialCompletionSequence.cs
#### TutorialLockedCabinet.cs
#### TutorialManualPages.cs
#### TutorialMemoryCompletionController.cs
#### TutorialMemoryEcho.cs
#### TutorialMemoryEffects.cs
#### TutorialMemoryFragment.cs
#### TutorialMemoryState.cs
#### TutorialProgressSave.cs
#### TutorialRewardBridge.cs
#### TutorialUIController.cs
#### TutorialVisualStateController.cs

### Level Specific\Customer 0
#### Customer01BarricadePreview.cs
A simple (temporary) script that allows a "barricade" bar to be lifted when player controller is near the collider. Allowing accessing to the next specified scene.

## Player
#### Interactor.cs
Handle player's interaction to object within Memory World.
#### PlayerController.cs
- Player Movements
#### PlayerSpriteAnimation.cs
Handle player sprite's animations with values from `PlayerController.cs`
#### PlayerFootstepAudio.cs
Plays footstep sfx when player moves within Memory World

## UI
#### EchoInventoryDisplay.cs
Handle the display of Memory Echo Inventory within a Memory world. Instantiates SlotDislpay.cs.
#### ManualUIController.cs
#### SettingsPanelLayout.cs
#### SlotDisplay.cs
For `MemoryEcho`, handles how the collected memory echo is displayed.
#### StartMenuController.cs
Only used in Scene `Start Menu`, handles all functions with UI Interactions.
#### UIButtonSound.cs
Plays a sound when button is interacted. Automatically added to ALL `Button` gameobject by `AudioManager.cs` periodically.
#### UIPointerDragPosition.cs

### UI\Shop
#### ShopCatalogue.cs
#### ShopMachineWakeEffect.cs
#### ShopManualDrag.cs
#### ShopUIController.cs
#### ShopUpgradePanelView.cs

## Utils
#### GameEffectAtlas.cs
#### GameplayInputPause.cs

## Misc
#### ScriptedAction.cs
Meant to provide a scriptable action using Unity Editor when creating Echo Sequence. Currently not in use.