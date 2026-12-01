using System;
using System.Collections.Generic;
using System.IO;
using FoodPop;
using UnityEditor;
using UnityEngine;

internal class CommandScript : IRunCommand
{
    private const string ArtRoot = "Assets/HotPot/Art/Sprites/Foods/HotPot";
    private const string PrefabRoot = "Assets/HotPot/Prefabs/Ingame/FinalFoods/Map2_HotPot";
    private const string IconPath = "Assets/HotPot/Config/FoodIconConfig_Map2.asset";
    private const string PlatePath = "Assets/HotPot/Art/Sprites/Table_Assets/plate_serve.png";

    // EN: Imports the two new ingredients and creates only missing Level31 plate and divided-pot prefabs.
    // VI: Import hai nguyên liệu mới và chỉ tạo prefab đĩa, nồi hai ngăn Level31 còn thiếu.
    public void Execute(ExecutionResult result)
    {
        ImportIngredientSprites(result);
        FoodIconConfig icons = RegisterIngredientIcons(result);
        BuildPlatePrefabs(icons, result);
        BuildDividedPot(result);
        AssetDatabase.SaveAssets();
        result.Log("Level31 artwork ready: two ingredient pairs, eight plate recipes and one divided pot.");
    }

    // EN: Applies the established 196px, centered, full-rectangle Sprite settings to the four new ingredient PNGs.
    // VI: Gán thiết lập Sprite 196px, tâm giữa và mesh chữ nhật đầy đủ cho bốn PNG nguyên liệu mới.
    private void ImportIngredientSprites(ExecutionResult result)
    {
        foreach (string name in new[] { "napa-cabbage", "pulled-noodles" })
            foreach (string state in new[] { "Raw", "Prepared" })
                ConfigureSprite(ArtRoot + "/" + state + "/" + name + ".png", result);
    }

    // EN: Keeps each new image at its supplied 196px resolution and enables Android ETC2 RGBA compression without rescaling.
    // VI: Giữ mỗi ảnh mới ở độ phân giải gốc 196px, bật nén Android ETC2 RGBA và không đổi kích thước.
    private void ConfigureSprite(string path, ExecutionResult result)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
            throw new InvalidOperationException("Missing artwork: " + path);
        importer.GetSourceTextureWidthAndHeight(out int width, out int height);
        if (width != 196 || height != 196 || width % 4 != 0 || height % 4 != 0)
            throw new InvalidOperationException("Expected a 196x196 compressible sprite: " + path);
        result.RegisterObjectModification(importer);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100f;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 256;
        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spritePivot = new Vector2(0.5f, 0.5f);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
        android.name = "Android";
        android.overridden = true;
        android.maxTextureSize = 256;
        android.format = TextureImporterFormat.ETC2_RGBA8;
        android.compressionQuality = 100;
        importer.SetPlatformTextureSettings(android);
        importer.SaveAndReimport();
    }

    // EN: Registers IDs54 and55 only, preserving the existing Map2 catalogue and all other asset references.
    // VI: Chỉ đăng ký ID54 và55, giữ nguyên bảng Map2 hiện có và mọi tham chiếu asset khác.
    private FoodIconConfig RegisterIngredientIcons(ExecutionResult result)
    {
        FoodIconConfig icons = AssetDatabase.LoadAssetAtPath<FoodIconConfig>(IconPath);
        if (icons == null)
            throw new InvalidOperationException("Missing Map2 icon catalogue.");
        result.RegisterObjectModification(icons);
        SetIngredientIcon(icons, (FoodType)54, "napa-cabbage");
        SetIngredientIcon(icons, (FoodType)55, "pulled-noodles");
        EditorUtility.SetDirty(icons);
        return icons;
    }

    // EN: Links one ingredient's raw/prepared artwork and Vegetable preparation category without changing its gameplay ID.
    // VI: Gán ảnh raw/prepared và nhóm sơ chế rau cho một nguyên liệu, không đổi ID gameplay.
    private void SetIngredientIcon(FoodIconConfig icons, FoodType type, string name)
    {
        if (!Enum.IsDefined(typeof(FoodType), type))
            throw new InvalidOperationException("Add the ingredient enum before running artwork setup: " + (int)type);
        FoodIconConfig.FoodIcon icon = icons.icons.Find(entry => entry != null && entry.foodType == type);
        if (icon == null)
        {
            icon = new FoodIconConfig.FoodIcon { foodType = type };
            icons.icons.Add(icon);
        }
        icon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtRoot + "/Raw/" + name + ".png");
        icon.preparedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtRoot + "/Prepared/" + name + ".png");
        if (icon.sprite == null || icon.preparedSprite == null)
            throw new InvalidOperationException("Unresolved ingredient sprites: " + name);
        icon.category = FoodCategory.Vegetable;
        icon.skipPreparation = false;
    }

    // EN: Creates eight distinct plate recipes with visible separated layers and the same first-ingredient rule used by the current simulator.
    // VI: Tạo tám công thức đĩa có lớp nguyên liệu tách rõ, giữ luật nguyên liệu đầu tiên như simulator hiện tại.
    private void BuildPlatePrefabs(FoodIconConfig icons, ExecutionResult result)
    {
        int[][] recipes =
        {
            new[] {34, 39, 42},
            new[] {46, 45, 41},
            new[] {34, 41, 54},
            new[] {46, 39, 54},
            new[] {34, 41, 42},
            new[] {46, 45, 54},
            new[] {46, 39, 45, 55},
            new[] {34, 41, 42, 55}
        };
        Sprite plate = AssetDatabase.LoadAssetAtPath<Sprite>(PlatePath);
        if (plate == null)
            throw new InvalidOperationException("Missing serving plate sprite.");
        foreach (int[] recipe in recipes)
        {
            string name = "Intro31_Plate_" + string.Join("_", recipe);
            string path = PrefabRoot + "/" + name + ".prefab";
            if (HasMatchingPrefab(path, recipe))
                continue;
            GameObject root = new GameObject(name);
            result.RegisterObjectCreation(root);
            FinalFoodView view = root.AddComponent<FinalFoodView>();
            SpriteRenderer plateRenderer = CreateRenderer(root.transform, "Plate", plate, Vector2.zero, 1f, 0, result);
            List<SpriteRenderer> layers = new List<SpriteRenderer>();
            for (int i = 0; i < recipe.Length; i++)
            {
                Sprite sprite = icons.GetIcon((FoodType)recipe[i], FoodState.Prepared);
                if (sprite == null)
                    throw new InvalidOperationException("Missing prepared sprite for ID" + recipe[i]);
                layers.Add(CreateRenderer(root.transform, "Ingredient_" + recipe[i], sprite,
                    IngredientPosition(recipe.Length, i), recipe.Length == 3 ? 0.46f : 0.42f, i + 1, result));
            }
            SetDishLayers(view, recipe, layers, plateRenderer, result);
            SaveNewPrefab(root, path, result);
        }
    }

    // EN: Skips a previously created matching prefab and rejects a name collision instead of overwriting another authored asset.
    // VI: Bỏ qua prefab đã tạo có công thức đúng và báo lỗi khi trùng tên, không ghi đè asset khác đã thiết kế.
    private bool HasMatchingPrefab(string path, int[] recipe)
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing == null)
            return false;
        FinalFoodView view = existing.GetComponent<FinalFoodView>();
        List<FoodType> types = new List<FoodType>();
        foreach (int id in recipe)
            types.Add((FoodType)id);
        if (view == null || !view.Matches(types) || view.AnyIngredientOrder)
            throw new InvalidOperationException("Unexpected existing recipe asset: " + path);
        return true;
    }

    // EN: Creates one sprite layer with explicit local placement and sorting inside its new recipe prefab.
    // VI: Tạo một lớp sprite có vị trí local và thứ tự vẽ rõ ràng trong prefab công thức mới.
    private SpriteRenderer CreateRenderer(Transform parent, string name, Sprite sprite, Vector2 position,
        float scale, int order, ExecutionResult result)
    {
        GameObject child = new GameObject(name);
        result.RegisterObjectCreation(child);
        child.transform.SetParent(parent, false);
        child.transform.localPosition = new Vector3(position.x, position.y, 0f);
        child.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer renderer = child.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        return renderer;
    }

    // EN: Places three ingredients in a triangle or four in a square, keeping their centers apart on the serving plate.
    // VI: Đặt ba nguyên liệu thành tam giác hoặc bốn thành hình vuông, giữ tâm tách nhau trên đĩa phục vụ.
    private Vector2 IngredientPosition(int count, int index)
    {
        if (count == 3)
        {
            Vector2[] points = {new Vector2(-0.31f, 0.19f), new Vector2(0.31f, 0.19f), new Vector2(0f, -0.30f)};
            return points[index];
        }
        return new Vector2(index % 2 == 0 ? -0.31f : 0.31f, index < 2 ? 0.27f : -0.27f);
    }

    // EN: Wires the recipe layers and optional container through the existing FinalFoodView serialized fields.
    // VI: Gán các lớp công thức và đồ đựng tùy chọn qua field serialize hiện có của FinalFoodView.
    private void SetDishLayers(FinalFoodView view, int[] recipe, List<SpriteRenderer> renderers,
        SpriteRenderer plate, ExecutionResult result)
    {
        result.RegisterObjectModification(view);
        SerializedObject serialized = new SerializedObject(view);
        SerializedProperty layers = serialized.FindProperty("layers");
        layers.arraySize = recipe.Length;
        for (int i = 0; i < recipe.Length; i++)
        {
            SerializedProperty layer = layers.GetArrayElementAtIndex(i);
            layer.FindPropertyRelative("ingredient").intValue = recipe[i];
            layer.FindPropertyRelative("renderer").objectReferenceValue = renderers[i];
        }
        serialized.FindProperty("plate").objectReferenceValue = plate;
        serialized.FindProperty("anyIngredientOrder").boolValue = false;
        serialized.FindProperty("isAnimate").boolValue = false;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // EN: Saves only a newly named recipe asset and disposes its temporary editing hierarchy.
    // VI: Chỉ lưu asset công thức tên mới và giải phóng hierarchy chỉnh sửa tạm.
    private void SaveNewPrefab(GameObject root, string path, ExecutionResult result)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        if (prefab == null)
            throw new InvalidOperationException("Could not save recipe prefab: " + path);
        result.RegisterObjectCreation(prefab);
        result.DestroyObject(root);
    }

    // EN: Creates two full-frame alpha-masked halves so each broth reveals only its own side of the supplied divided-pot artwork.
    // VI: Tạo hai nửa giữ nguyên khung bằng mặt nạ alpha để mỗi nước lẩu chỉ hiện phía tương ứng của ảnh nồi hai ngăn được cấp.
    private void BuildDividedPot(ExecutionResult result)
    {
        string sourcePath = ArtRoot + "/Intro/dual-tomato-bone.png";
        string leftPath = ArtRoot + "/Intro/dual-tomato-bone-left.png";
        string rightPath = ArtRoot + "/Intro/dual-tomato-bone-right.png";
        ConfigureSprite(sourcePath, result);
        CreateHalfSprites(sourcePath, leftPath, rightPath, result);
        ConfigureSprite(leftPath, result);
        ConfigureSprite(rightPath, result);
        int[] recipe = {29, 31};
        string path = PrefabRoot + "/Intro31_Pot_TomatoBone.prefab";
        if (HasMatchingPrefab(path, recipe))
            return;
        GameObject root = new GameObject("Intro31_Pot_TomatoBone");
        result.RegisterObjectCreation(root);
        FinalFoodView view = root.AddComponent<FinalFoodView>();
        List<SpriteRenderer> layers = new List<SpriteRenderer>
        {
            CreateRenderer(root.transform, "TomatoHalf", AssetDatabase.LoadAssetAtPath<Sprite>(leftPath), Vector2.zero, 1f, 0, result),
            CreateRenderer(root.transform, "BoneHalf", AssetDatabase.LoadAssetAtPath<Sprite>(rightPath), Vector2.zero, 1f, 1, result)
        };
        SetDishLayers(view, recipe, layers, null, result);
        SaveNewPrefab(root, path, result);
    }

    // EN: Copies pixels without changing color or size, zeroing only the alpha outside each image half.
    // VI: Chép pixel không đổi màu hay kích thước, chỉ đưa alpha về không ở phía ngoài mỗi nửa ảnh.
    private void CreateHalfSprites(string sourcePath, string leftPath, string rightPath, ExecutionResult result)
    {
        Texture2D source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        result.RegisterObjectCreation(source);
        if (!ImageConversion.LoadImage(source, File.ReadAllBytes(sourcePath)))
            throw new InvalidOperationException("Could not decode divided-pot PNG.");
        Color32[] pixels = source.GetPixels32();
        foreach (bool left in new[] {true, false})
        {
            Color32[] masked = (Color32[])pixels.Clone();
            for (int y = 0; y < source.height; y++)
                for (int x = 0; x < source.width; x++)
                    if (left ? x >= source.width / 2 : x < source.width / 2)
                        masked[y * source.width + x].a = 0;
            Texture2D output = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            result.RegisterObjectCreation(output);
            output.SetPixels32(masked);
            output.Apply();
            File.WriteAllBytes(left ? leftPath : rightPath, ImageConversion.EncodeToPNG(output));
            result.DestroyObject(output);
        }
        result.DestroyObject(source);
    }
}
