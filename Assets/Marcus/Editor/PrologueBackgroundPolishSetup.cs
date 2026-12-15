using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Replace the graduation art without rebuilding characters, motion or framing.
// Background people are separate, stationary layers behind the story actors.
public static class PrologueBackgroundPolishSetup
{
    public const string LibraryPath = "Assets/Marcus/Cutscenes/Resources/Prologue/PrologueCutscenes.asset";
    public const string TextureRoot = "Assets/Marcus/Cutscenes/Prologue/Textures";
    internal const string FoliageTextureName = "graduation-foreground-overscan-324x180";

    [MenuItem("The Memory Shop/Cutscenes/Apply Clean Graduation Backgrounds")]
    public static void Apply()
    {
        PrologueCutsceneLibrary library = AssetDatabase.LoadAssetAtPath<PrologueCutsceneLibrary>(LibraryPath);
        if (library == null || library.shots == null)
            throw new InvalidOperationException("Build the prologue shot library before applying its background polish.");
        foreach (string id in new[] { "courtyard", "conversation", "handover" })
        {
            PrologueShot shot = library.Find(id);
            if (shot == null || shot.layers == null)
                throw new InvalidOperationException("The prologue is missing its authored shot: " + id);
        }

        Texture2D courtyard = Texture("courtyard-clean-320x180", 320, 180);
        Texture2D handover = Texture("key-closeup-clean-320x180", 320, 180);
        Texture2D crowdLeft = Texture("graduation-crowd-left-44x48", 44, 48);
        Texture2D crowdRight = Texture("graduation-crowd-right-48x48", 48, 48);
        Texture2D foliage = Texture(FoliageTextureName, 324, 180);

        foreach (string id in new[] { "courtyard", "conversation" })
        {
            PrologueShot shot = library.Find(id);
            shot.background = courtyard;
            PrologueLayer[] existing = shot.layers.Where(layer => layer == null ||
                (layer.name != "CrowdLeft" && layer.name != "CrowdRight")).ToArray();
            PrologueLayer foreground = existing.FirstOrDefault(layer => layer?.name == "Foliage");
            if (foreground != null)
                foreground.texture = foliage;
            shot.layers = new[] {
                Crowd("CrowdLeft", crowdLeft, new Vector2(35, 58)),
                Crowd("CrowdRight", crowdRight, new Vector2(248, 56))
            }.Concat(existing).ToArray();
        }
        library.Find("handover").background = handover;
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        Debug.Log("PROLOGUE_BACKGROUNDS_READY: courtyard, crowd, and foreground textures on the same pixel grid.");
    }

    private static PrologueLayer Crowd(string id, Texture2D texture, Vector2 position)
    {
        return new PrologueLayer {
            name = id, characterId = string.Empty, texture = texture,
            position = position, size = new Vector2(texture.width, texture.height),
            color = Color.white, frameCount = 1, sway = false
        };
    }

    private static Texture2D Texture(string name, int width, int height)
    {
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(TextureRoot + "/" + name + ".png");
        if (texture == null || texture.width != width || texture.height != height)
            throw new InvalidOperationException($"Expected a {width}x{height} prologue texture: {name}");
        return texture;
    }
}
