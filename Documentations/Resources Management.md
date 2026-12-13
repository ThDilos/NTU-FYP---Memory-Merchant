Currently we have 2 ways of loading resources into a scene:
1. Traditional "Drag Asset into Component SerializeField".
2. Load Resources using `Resources.Load()` in script.

Obviously, unless a script is served in a single scene, the first method is more scalable and preferred.\
In method 2, you'd need to constantly change a script content for each new script added.

However, in some scenarios, the second method is better:\
E.g. `AudioManager.cs`\
This script is used in all scenes, its SFXes are loaded from a single folder.\
This _Might_ be better.

# Proposed Structure (Going Forward)
Ultimately I prefer the first method (Loading resources using Unity Inspector)

But since there are already several scripts using the second method (`Resources.Load()`), I propose this structure to manage the assets added to this project.

> Given `Resources.Load()` in script looks up any folder named `"Resources"`, we can have a single `Resources` folder containing every runtime-sprite.

Create a **Single** directory `Resources` under "Assets": `/Assets/Resources/`\
Within `Resources`, create respective sub-directory denoting the type of the asset.

E.g.
```
/Assets/Resources/
            |__Audio
            |__Sprite
            |__AnimationClip
            |__...
```

And in the scripts, to referencing the respective assets, use `Resources.Load<Asset_Type>("{Asset_Type}/{Other_Sub_Directories}")`\
> E.g. Given all BGMs placed under `Assets/Resources/Audio/BGM/`, SoundEffects under `Assets/Resources/Audio/SFX/`\
> To load the resources into the script instance:
>
>AudioClip[] backgroundMusics = Resources.LoadAll<AudioClip>("Audio/BGM");\
>AudioClip[] sfxes = Resources.LoadAll<AudioClip>("Audio/SFX");

For other assets that are not meant to be loaded using `Resouces`, we can either:
1. Keep them directly under `/Assets/`, like `/Assets/Audio/...`
2. Also put them into `/Assets/Resources/...` directory, which might confuse things as scripts are accessing this directory