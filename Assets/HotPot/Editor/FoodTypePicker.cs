using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FoodPop
{
    // EN: Shares map-filtered ingredient choices between catalogue and level editors.
    // VI: Dùng chung lựa chọn nguyên liệu theo map cho editor bảng icon và level.
    public static class FoodTypePicker
    {
        // EN: Identifies Map2_ ingredients while allowing an empty board cell in either map.
        // VI: Nhận diện nguyên liệu Map2_ và cho phép ô board trống ở cả hai map.
        public static bool BelongsToMap(FoodType type, bool map2)
        {
            return type == FoodType.None || type.ToString().StartsWith("Map2_", StringComparison.Ordinal) == map2;
        }

        // EN: Draws only the map's types and preserves existing data until a choice is made.
        // VI: Chỉ vẽ type của map và giữ dữ liệu hiện có tới khi người dùng chọn giá trị mới.
        public static void Draw(Rect rect, SerializedProperty property, bool map2)
        {
            var values = new List<int>();
            var labels = new List<string>();
            foreach (FoodType type in Enum.GetValues(typeof(FoodType)))
            {
                if (!BelongsToMap(type, map2))
                    continue;
                values.Add((int)type);
                labels.Add(type.ToString());
            }
            int selected = values.IndexOf(property.intValue);
            EditorGUI.BeginChangeCheck();
            int next = EditorGUI.Popup(rect, selected, labels.ToArray());
            if (EditorGUI.EndChangeCheck() && next >= 0)
                property.intValue = values[next];
        }
    }
}
