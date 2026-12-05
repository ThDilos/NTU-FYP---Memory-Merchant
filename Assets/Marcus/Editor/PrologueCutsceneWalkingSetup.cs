using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Story actors have their own proportions. Never modify the Memory World sheet.
public static class PrologueCutsceneWalkingSetup
{
    private const string TextureRoot = "Assets/Marcus/Cutscenes/Prologue/Textures/";
    private const string SheetPath = TextureRoot + "jade-prologue-walk.png";
    private const string IdlePath = TextureRoot + "jade-prologue-smile.png";
    private const string BlinkPath = TextureRoot + "jade-prologue-blink.png";
    private const int FrameWidth = 64;
    private const int FrameHeight = 96;
    private const int WalkFrameCount = 8;
    private const string Library = "Assets/Marcus/Cutscenes/Resources/Prologue/PrologueCutscenes.asset";
    private const string ShopSpriteSheet = "Assets/Marcus/Environment/FYP memory merchant-Sheet.png";
    private const long ShopSpriteId = -6728740883493928157L;

    [MenuItem("The Memory Shop/Cutscenes/Use Cutscene Walking Sprites")]
    public static void Apply()
    {
        PrologueCutsceneLibrary library = AssetDatabase.LoadAssetAtPath<PrologueCutsceneLibrary>(Library);
        if (library == null) throw new InvalidOperationException("Build the prologue shot library first.");
        PrepareTextures();
        PrologueShot exterior = library.Find("exterior");
        PrologueShot interior = library.Find("interior");
        if (exterior == null || interior == null) throw new InvalidOperationException("The prologue shop shots are missing.");
        PrologueLayer exteriorJade = CreateExteriorJade();
        PrologueLayer shopJade = CreateShopJade();
        ReplaceJade(exterior, exteriorJade);
        ReplaceJade(interior, shopJade);
        interior.actions = interior.actions.Where(a => a.id != "enter").ToArray();
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        Debug.Log($"CUTSCENE_WALK_READY: {exteriorJade.frameCount} exterior frames at {exteriorJade.framesPerSecond} frames per second, with the existing shop sprite indoors.");
    }

    internal static void PrepareTextures()
    {
        Import(SheetPath, FrameWidth * WalkFrameCount, FrameHeight);
        Import(IdlePath, FrameWidth, FrameHeight);
        Import(BlinkPath, FrameWidth, FrameHeight);
    }

    internal static PrologueLayer CreateStandingJade()
    {
        return new PrologueLayer
        {
            name = "Jade",
            texture = AssetDatabase.LoadAssetAtPath<Texture2D>(IdlePath),
            blink = AssetDatabase.LoadAssetAtPath<Texture2D>(BlinkPath),
            position = new Vector2(98, 58),
            size = new Vector2(FrameWidth, FrameHeight)
        };
    }

    internal static PrologueLayer CreateExteriorJade()
    {
        PrologueLayer jade = CreateStandingJade();
        jade.idleTexture = jade.texture;
        jade.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath);
        jade.blink = null;
        jade.frameCount = WalkFrameCount;
        jade.framesPerSecond = 8f;
        return jade;
    }

    internal static PrologueLayer CreateShopJade()
    {
        Sprite sprite = AssetDatabase.LoadAllAssetRepresentationsAtPath(ShopSpriteSheet).OfType<Sprite>()
            .FirstOrDefault(s => AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s, out string _, out long id) && id == ShopSpriteId);
        if (sprite == null) throw new InvalidOperationException("The shop's Jade sprite is missing from " + ShopSpriteSheet);
        return new PrologueLayer
        {
            name = "Jade",
            sprite = sprite,
            position = new Vector2(147, 60),
            size = sprite.rect.size
        };
    }

    private static void ReplaceJade(PrologueShot shot, PrologueLayer replacement)
    {
        int originalIndex = Array.FindIndex(shot.layers, layer => layer.name == "Jade");
        if (originalIndex < 0) throw new InvalidOperationException("The shot is missing Jade: " + shot.id);
        if (shot.id == "interior")
        {
            // The gameplay sprite sits behind the machine layer.
            shot.layers = new[] { replacement }.Concat(shot.layers.Where(layer => layer.name != "Jade")).ToArray();
        }
        else
        {
            replacement.position = shot.layers[originalIndex].position;
            shot.layers[originalIndex] = replacement;
        }
    }

    private static void Import(string path, int width, int height)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            throw new InvalidOperationException("Missing prologue Jade texture: " + path);
        importer.textureType = TextureImporterType.Default;
        importer.filterMode = FilterMode.Point;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaSource = TextureImporterAlphaSource.FromInput;
        importer.alphaIsTransparency = false;
        importer.maxTextureSize = 4096;
        importer.SaveAndReimport();
        Texture2D image = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (image == null || image.width != width || image.height != height)
            throw new InvalidOperationException("Prologue Jade texture was resized on import: " + path);
    }
}
