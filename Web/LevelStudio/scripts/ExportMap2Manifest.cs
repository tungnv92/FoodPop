using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using FoodPop;
using System.Collections.Generic;

internal class CommandScript : IRunCommand
{
    private readonly List<string> sprites = new List<string>();
    private readonly HashSet<string> keys = new HashSet<string>();

    // EN: Exports Map2 recipes, decorative plate artwork and preparation references without modifying Unity assets.
    // VI: Xuất công thức Map2, ảnh đĩa trang trí và tham chiếu sơ chế mà không sửa asset Unity.
    public void Execute(ExecutionResult result)
    {
        var config = AssetDatabase.LoadAssetAtPath<FoodIconConfig>("Assets/HotPot/Config/FoodIconConfig_Map2.asset");
        var icons = new List<string>();
        foreach (var icon in config.icons)
            icons.Add("{\"id\":" + (int)icon.foodType + ",\"name\":" + Quote(icon.foodType.ToString()) + ",\"raw\":" + Quote(SpriteKey(icon.sprite)) + ",\"prepared\":" + Quote(SpriteKey(icon.preparedSprite)) + ",\"skipPreparation\":" + (icon.skipPreparation ? "true" : "false") + "}");
        var dishes = new List<string>();
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/HotPot/Prefabs/Ingame/FinalFoods/Map2_HotPot" }))
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            var view = prefab.GetComponent<FinalFoodView>();
            if (view == null) continue;
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(view, out string assetGuid, out long fileId);
            var layers = new List<string>();
            var ingredients = new List<string>();
            var used = new HashSet<SpriteRenderer>();
            AddPictureLayer(view.Plate, 0, used, layers);
            foreach (var layer in view.Layers)
            {
                ingredients.Add(((int)layer.ingredient).ToString());
                AddPictureLayer(layer.renderer, (int)layer.ingredient, used, layers);
            }
            dishes.Add("{\"guid\":" + Quote(assetGuid) + ",\"fileID\":" + Quote(fileId.ToString()) + ",\"name\":" + Quote(prefab.name) + ",\"duration\":0,\"ingredients\":[" + string.Join(",", ingredients) + "],\"layers\":[" + string.Join(",", layers) + "]}");
        }
        var actions = new List<string>();
        const string scenePath = "Assets/HotPot/Scenes/HotPotDemo.unity";
        var scene = SceneManager.GetSceneByPath(scenePath);
        bool opened = !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
        foreach (var root in scene.GetRootGameObjects())
            foreach (var chef in root.GetComponentsInChildren<ChefAnims>(true))
                foreach (var icon in config.icons)
                    if (!icon.skipPreparation)
                        actions.Add("{\"id\":" + (int)icon.foodType + ",\"name\":" + Quote(chef.GetPreparationAnimationName(icon.foodType)) + ",\"duration\":" + Number(chef.GetPreparationDuration(icon.foodType)) + "}");
        if (opened) EditorSceneManager.CloseScene(scene, true);
        string output = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).FullName, "tmp/map2-web-export.json");
        System.IO.File.WriteAllText(output, "{\"icons\":[" + string.Join(",", icons) + "],\"dishes\":[" + string.Join(",", dishes) + "],\"sprites\":[" + string.Join(",", sprites) + "],\"actions\":[" + string.Join(",", actions) + "]}");
        result.Log("Exported " + icons.Count + " icons, " + dishes.Count + " dishes and " + sprites.Count + " sprites.");
    }

    // EN: Escapes JSON string values without numeric conversion.
    // VI: Escape giá trị chuỗi JSON mà không chuyển thành số.
    private static string Quote(string value) => "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    // EN: Records one sprite using its stable GUID/local ID and original source path.
    // VI: Ghi mỗi sprite theo GUID/ID cục bộ cố định và đường dẫn nguồn gốc.
    private string SpriteKey(Sprite sprite)
    {
        AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite, out string guid, out long fileId);
        string key = guid + "_" + fileId;
        if (keys.Add(key)) sprites.Add("{\"key\":" + Quote(key) + ",\"name\":" + Quote(sprite.name) + ",\"path\":" + Quote(AssetDatabase.GetAssetPath(sprite)) + ",\"width\":" + Number(sprite.rect.width) + ",\"height\":" + Number(sprite.rect.height) + "}");
        return key;
    }

    // EN: Formats JSON numbers independently of editor locale.
    // VI: Định dạng số JSON không phụ thuộc ngôn ngữ editor.
    private static string Number(float value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);

    // EN: Adds one unique renderer to the picture; ingredient zero marks decoration without adding a recipe ingredient.
    // VI: Thêm một renderer duy nhất vào hình; nguyên liệu số không đánh dấu trang trí và không thêm vào công thức.
    private void AddPictureLayer(SpriteRenderer renderer, int ingredient, HashSet<SpriteRenderer> used, List<string> layers)
    {
        if (renderer == null || !used.Add(renderer)) return;
        var transform = renderer.transform;
        layers.Add("{\"ingredient\":" + ingredient + ",\"sprite\":" + Quote(SpriteKey(renderer.sprite)) + ",\"x\":" + Number(transform.localPosition.x) + ",\"y\":" + Number(transform.localPosition.y) + ",\"sx\":" + Number(transform.localScale.x) + ",\"sy\":" + Number(transform.localScale.y) + ",\"width\":" + Number(renderer.sprite.rect.width / renderer.sprite.pixelsPerUnit) + ",\"height\":" + Number(renderer.sprite.rect.height / renderer.sprite.pixelsPerUnit) + ",\"order\":" + renderer.sortingOrder + "}");
    }
}
