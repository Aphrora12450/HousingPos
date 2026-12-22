using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HousingPos.Objects;
using Lumina.Excel.Sheets;
using Newtonsoft.Json;

namespace HousingPos
{
    /// <summary>
    /// Converts a HousingPos preset to the MakePlace layout JSON format. The actual application is done by
    /// MakePlacePlugin after it receives this JSON through the IPC endpoint below.
    /// </summary>
    public static class MakePlaceIntegration
    {
        public const string ApplyPresetIpc = "HousingPos.MakePlace.ApplyPreset";

        private sealed class MakePlaceTransform
        {
            public float[] location { get; set; } = new float[3];
            public float[] rotation { get; set; } = new float[4] { 0, 0, 0, 1 };
            public float[] scale { get; set; } = new float[3] { 1, 1, 1 };
        }

        private sealed class MakePlaceFurniture
        {
            public string name { get; set; } = string.Empty;
            public uint itemId { get; set; }
            public MakePlaceTransform transform { get; set; } = new MakePlaceTransform();
            public Dictionary<string, object> properties { get; set; } = new Dictionary<string, object>();
        }

        private sealed class MakePlaceLayout
        {
            // MakePlace stores interior positions in centimetres, in X/Z/Y order.
            public float interiorScale { get; set; } = 100f;
            public List<MakePlaceFurniture> interiorFurniture { get; set; } = new List<MakePlaceFurniture>();
        }

        public static int CountFurniture(IEnumerable<HousingItem> items)
        {
            return ExpandItems(items).Count();
        }

        /// <summary>
        /// Yields all furniture in the preset, including items stored inside HousingPos groups.
        /// </summary>
        private static IEnumerable<HousingItem> ExpandItems(IEnumerable<HousingItem> items)
        {
            if (items == null) yield break;

            foreach (var item in items)
            {
                if (item == null) continue;

                yield return item;

                if (item.children != null)
                {
                    foreach (var child in ExpandItems(item.children))
                        yield return child;
                }
            }
        }

        /// <summary>
        /// Builds the same JSON layout format MakePlace reads with "Load From".
        /// </summary>
        public static string BuildLayoutJson(IEnumerable<HousingItem> items)
        {
            var layout = new MakePlaceLayout();

            foreach (var item in ExpandItems(items))
            {
                // HousingPos stores rotation as an angle in radians around the Y axis.
                // MakePlace stores an X/Y/Z/W quaternion (rotation around Z is what it uses for furniture).
                var rotation = Quaternion.CreateFromYawPitchRoll(0f, 0f, -item.Rotate);
                var furniture = new MakePlaceFurniture
                {
                    name = item.Name ?? string.Empty,
                    itemId = item.ItemKey,
                    transform = new MakePlaceTransform
                    {
                        location = new[] { item.X * 100f, item.Z * 100f, item.Y * 100f },
                        rotation = new[] { rotation.X, rotation.Y, rotation.Z, rotation.W },
                        scale = new[] { 1f, 1f, 1f },
                    },
                };

                if (item.Stain != 0)
                {
                    var stains = HousingPos.Data.GetExcelSheet<Stain>();
                    var stain = stains.GetRowOrDefault(item.Stain);
                    if (stain != null)
                    {
                        furniture.properties["color"] = FormatStainColor(stain.Value.Color);
                    }
                }

                layout.interiorFurniture.Add(furniture);
            }

            return JsonConvert.SerializeObject(layout);
        }

        // MakePlace's color property is RRGGBBAA, as written by its own ExportLayout().
        private static string FormatStainColor(uint stainColor)
        {
            var r = (stainColor >> 16) & 0xFF;
            var g = (stainColor >> 8) & 0xFF;
            var b = stainColor & 0xFF;
            var a = (stainColor >> 24) & 0xFF;
            return $"{r:X2}{g:X2}{b:X2}{a:X2}";
        }
    }
}
