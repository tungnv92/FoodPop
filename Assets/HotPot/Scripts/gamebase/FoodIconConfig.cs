using System;
using System.Collections.Generic;
using UnityEngine;

namespace FoodPop
{
    // EN: Central table mapping every FoodType to its icon sprite; shared by gameplay and tools.
    // VI: Bảng trung tâm ánh xạ mỗi FoodType với sprite icon của nó; dùng chung cho gameplay và công cụ.
    [CreateAssetMenu(fileName = "FoodIconConfig", menuName = "Hot Pot/Food Icon Config")]
    public class FoodIconConfig : ScriptableObject
    {
        // EN: One entry: a food type and the sprite shown for it.
        // VI: Một dòng: loại nguyên liệu và sprite hiển thị cho nó.
        [Serializable]
        public class FoodIcon
        {
            public FoodType foodType;
            public Sprite sprite;
            public Sprite preparedSprite;
            [Tooltip("Nhóm sơ chế (tiếng dao và vụn khi cắt); Auto = dùng mặc định theo loại nguyên liệu.")]
            public FoodCategory category = FoodCategory.Auto;
            [Tooltip("Âm thanh dao chặt riêng của nguyên liệu này; để trống sẽ dùng âm thanh theo nhóm.")]
            public AudioClip chopSound;
            [Tooltip("Các biến thể tiếng chặt thêm (tùy chọn); mỗi nhát chọn ngẫu nhiên giữa tiếng chính và các biến thể để đỡ lặp lại.")]
            public AudioClip[] chopSoundVariants;
            [Tooltip("Các thời điểm (giây, tăng dần, tính từ lúc bắt đầu chế biến) phát tiếng; để trống = phát mỗi nhát chặt.")]
            public float[] chopSoundTimes;
            [Tooltip("Âm thanh riêng khi nguyên liệu bay tới khay/cốc của khách (ví dụ đá rơi vào cốc); để trống dùng tiếng phục vụ chung.")]
            public AudioClip serveSound;
            [Tooltip("Prefab vụn riêng của nguyên liệu này bắn ra mỗi nhát chặt; để trống sẽ dùng vụn theo nhóm.")]
            public ParticleEffect chopDebris;
            [Tooltip("Không cần sơ chế: lên băng chuyền là đã dùng được ngay, đầu bếp bỏ qua (ví dụ muối, đá).")]
            public bool skipPreparation;
        }

        [Tooltip("Mỗi loại nguyên liệu một dòng; dùng nút \"Tự điền từ Art/Sprites/Foods\" trong menu ⋮ để điền nhanh.")]
        public List<FoodIcon> icons = new List<FoodIcon>();

        [Tooltip("Bật cho bảng chỉ chứa nguyên liệu map 2.")]
        [SerializeField] private bool isMap2;
        [Tooltip("Bảng nguyên liệu map 2 được tra cứu khi type có tiền tố Map2_; để trống trên chính bảng map 2.")]
        [SerializeField] private FoodIconConfig map2Icons;

        // EN: Resolves the map's entry and returns its state sprite, using raw when prepared artwork is missing.
        // VI: Tra dòng thuộc map và trả sprite theo trạng thái, dùng ảnh thô nếu thiếu ảnh sơ chế.
        public Sprite GetIcon(FoodType type, FoodState state = FoodState.Raw)
        {
            if (type == FoodType.None)
                return null;
            FoodIcon icon = Find(type);
            return icon == null ? null : state == FoodState.Prepared && icon.preparedSprite != null ? icon.preparedSprite : icon.sprite;
        }

        // EN: Returns the category from the ingredient's map catalogue, or Auto when absent.
        // VI: Trả nhóm sơ chế từ bảng của map chứa nguyên liệu, hoặc Auto nếu không có.
        public FoodCategory GetCategoryOverride(FoodType type)
        {
            FoodIcon icon = Find(type);
            return icon != null ? icon.category : FoodCategory.Auto;
        }

        // EN: True when the food type must be prepared by the chef before customers can use it; false for entries marked skipPreparation (e.g. salt, ice).
        // VI: True khi loại nguyên liệu cần đầu bếp sơ chế trước khi khách dùng được; false với dòng được đánh dấu skipPreparation (ví dụ muối, đá).
        public bool NeedsPreparation(FoodType type)
        {
            FoodIcon entry = Find(type);
            return entry == null || !entry.skipPreparation;
        }

        // EN: Returns a chop sound for a food type, picked at random among its main sound and variants; null when it should fall back to its group's sound.
        // VI: Trả về một tiếng chặt cho loại nguyên liệu, chọn ngẫu nhiên giữa tiếng chính và các biến thể; null khi cần dùng âm thanh theo nhóm.
        public AudioClip GetChopSound(FoodType type)
        {
            FoodIcon entry = Find(type);
            if (entry == null)
                return null;
            int variants = entry.chopSoundVariants != null ? entry.chopSoundVariants.Length : 0;
            int pick = UnityEngine.Random.Range(0, variants + 1);
            AudioClip clip = pick == 0 ? entry.chopSound : entry.chopSoundVariants[pick - 1];
            return clip != null ? clip : entry.chopSound;
        }

        // EN: Returns the ascending times (seconds into preparation) at which the food's sound plays, or null when it plays on every chop.
        // VI: Trả các thời điểm tăng dần (giây kể từ lúc bắt đầu chế biến) phát tiếng của món, hoặc null khi phát theo mỗi nhát chặt.
        public float[] GetChopSoundTimes(FoodType type)
        {
            FoodIcon entry = Find(type);
            return entry != null && entry.chopSoundTimes != null && entry.chopSoundTimes.Length > 0 ? entry.chopSoundTimes : null;
        }

        // EN: Returns the food's own sound for landing on a customer's tray, or null to use the shared serve sound.
        // VI: Trả âm thanh riêng khi món đáp xuống khay khách, hoặc null để dùng tiếng phục vụ chung.
        public AudioClip GetServeSound(FoodType type)
        {
            FoodIcon entry = Find(type);
            return entry != null ? entry.serveSound : null;
        }

        // EN: Returns the chop debris prefab set for a food type, or null when it should fall back to its group's debris.
        // VI: Trả về prefab vụn riêng của loại nguyên liệu, hoặc null khi cần dùng vụn theo nhóm.
        public ParticleEffect GetChopDebris(FoodType type)
        {
            FoodIcon entry = Find(type);
            return entry != null ? entry.chopDebris : null;
        }

        // EN: Routes Map2_ types to their separate catalogue; otherwise searches this map's entries.
        // VI: Chuyển type Map2_ sang bảng riêng; các type khác được tìm trong bảng hiện tại.
        private FoodIcon Find(FoodType type)
        {
            if (!isMap2 && map2Icons != null && type.ToString().StartsWith("Map2_", StringComparison.Ordinal))
                return map2Icons.Find(type);
            foreach (FoodIcon icon in icons)
            {
                if (icon != null && icon.foodType == type)
                    return icon;
            }
            return null;
        }

#if UNITY_EDITOR
        // EN: Fills only this map's entries and strips Map2_ when resolving artwork filenames.
        // VI: Chỉ điền nguyên liệu thuộc map của bảng và bỏ Map2_ khi tìm tên file ảnh.
        [ContextMenu("Tự điền từ Art/Sprites/Foods")]
        private void FillFromFoodsFolder()
        {
            UnityEditor.Undo.RecordObject(this, "Fill Food Icons");
            icons.RemoveAll(icon => icon == null || !Enum.IsDefined(typeof(FoodType), icon.foodType));
            foreach (FoodType type in Enum.GetValues(typeof(FoodType)))
            {
                if (type == FoodType.None)
                    continue;
                string typeName = type.ToString();
                bool belongsToMap2 = typeName.StartsWith("Map2_", StringComparison.Ordinal);
                if (belongsToMap2 != isMap2)
                    continue;
                if (belongsToMap2)
                    typeName = typeName.Substring(5);
                string file = System.Text.RegularExpressions.Regex.Replace(typeName, "(?<!^)([A-Z])", "-$1").ToLowerInvariant();
                string root = belongsToMap2
                    ? "Assets/HotPot/Art/Sprites/Foods/HotPot"
                    : type == FoodType.TeaLeaves || type == FoodType.Ice
                    ? "Assets/HotPot/Art/Sprites/Foods/Drinks"
                    : type == FoodType.Edamame || type == FoodType.Salt
                        ? "Assets/HotPot/Art/Sprites/Foods/Edamame"
                        : type == FoodType.ChickenThigh || type == FoodType.ChickenBites || type == FoodType.ChickenWing || type == FoodType.ChickenBreast || type == FoodType.TeriyakiSauce
                            ? "Assets/HotPot/Art/Sprites/Foods/Yakitori"
                            : "Assets/HotPot/Art/Sprites/Foods/Sushi";
                Sprite shared = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"{root}/Shared/{file}.png");
                FoodIcon entry = icons.Find(icon => icon != null && icon.foodType == type);
                if (entry == null)
                {
                    entry = new FoodIcon { foodType = type };
                    icons.Add(entry);
                }
                if (entry.sprite == null)
                    entry.sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"{root}/Raw/{file}.png") ?? shared;
                if (entry.preparedSprite == null)
                    entry.preparedSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"{root}/Prepared/{file}.png") ?? shared;
            }
            icons.Sort((a, b) => ((int)a.foodType).CompareTo((int)b.foodType));
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
