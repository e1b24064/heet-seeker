using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>家具の1枚の絵の中で、どこに何が描いてあるか。80ドットが1m。</summary>
    internal static class FurniturePicture
    {
        private const float Side = 512f;
        private const float DotsPerMeter = 80f;

        public static readonly Rect BooksA = At(0f, 256f, 128f, 64f);
        public static readonly Rect BooksB = At(0f, 320f, 128f, 64f);
        public static readonly Rect ClockFace = At(128f, 256f, 64f, 64f);
        public static readonly Rect Mirror = At(192f, 256f, 64f, 64f);
        public static readonly Rect PianoKeys = At(256f, 256f, 128f, 32f);
        public static readonly Rect LeatherTop = At(384f, 320f, 64f, 64f);
        public static readonly Rect MahoganyPanel = At(448f, 288f, 64f, 96f);
        public static readonly Rect OakPanel = At(0f, 384f, 64f, 96f);
        public static readonly Rect WhitePanel = At(128f, 384f, 64f, 96f);
        public static readonly Rect MahoganyDrawer = At(64f, 384f, 64f, 32f);
        public static readonly Rect OakDrawer = At(64f, 416f, 64f, 32f);
        public static readonly Rect CrateSide = At(128f, 320f, 64f, 64f);
        public static readonly Rect Dishes = At(192f, 320f, 64f, 64f);
        public static readonly Rect Butterflies = At(192f, 384f, 64f, 64f);
        public static readonly Rect Painting = At(256f, 352f, 64f, 48f);
        public static readonly Rect Eye = At(448f, 416f, 32f, 32f);
        public static readonly Rect LogEnd = At(448f, 256f, 32f, 32f);
        public static readonly Rect LabelRed = At(64f, 448f, 32f, 32f);
        public static readonly Rect LabelGreen = At(96f, 448f, 32f, 32f);
        public static readonly Rect LabelYellow = At(64f, 480f, 32f, 32f);
        public static readonly Rect LabelBlue = At(96f, 480f, 32f, 32f);

        // 絵の左上からのドット数
        private static readonly Dictionary<FurnitureSkin, Rect> Skins = new Dictionary<FurnitureSkin, Rect>
        {
            { FurnitureSkin.Mahogany, new Rect(0f, 0f, 128f, 128f) },
            { FurnitureSkin.Oak, new Rect(128f, 0f, 128f, 128f) },
            { FurnitureSkin.Cloth, new Rect(256f, 0f, 128f, 128f) },
            { FurnitureSkin.Fur, new Rect(384f, 0f, 128f, 128f) },
            { FurnitureSkin.Linen, new Rect(0f, 128f, 128f, 128f) },
            { FurnitureSkin.Enamel, new Rect(128f, 128f, 128f, 128f) },
            { FurnitureSkin.Steel, new Rect(256f, 128f, 128f, 128f) },
            { FurnitureSkin.Stone, new Rect(384f, 128f, 128f, 128f) },
            { FurnitureSkin.Lacquer, new Rect(256f, 288f, 64f, 64f) },
            { FurnitureSkin.FireBrick, new Rect(320f, 288f, 64f, 64f) },
            { FurnitureSkin.Bark, new Rect(384f, 256f, 64f, 64f) },
            { FurnitureSkin.LogEnd, new Rect(448f, 256f, 32f, 32f) },
            { FurnitureSkin.Brass, new Rect(480f, 256f, 32f, 32f) },
            { FurnitureSkin.Leather, new Rect(392f, 328f, 48f, 48f) },
            { FurnitureSkin.Quilt, new Rect(256f, 400f, 128f, 112f) },
            { FurnitureSkin.Wool, new Rect(384f, 384f, 64f, 64f) },
            { FurnitureSkin.PaleFur, new Rect(384f, 448f, 64f, 64f) },
            { FurnitureSkin.Ash, new Rect(448f, 448f, 64f, 64f) },
            { FurnitureSkin.Marble, new Rect(192f, 448f, 64f, 64f) },
            { FurnitureSkin.GreenGlass, new Rect(448f, 384f, 32f, 32f) },
            { FurnitureSkin.Ivory, new Rect(480f, 384f, 32f, 32f) },
            { FurnitureSkin.Wax, new Rect(480f, 416f, 32f, 32f) },
            { FurnitureSkin.DarkWood, new Rect(0f, 480f, 64f, 32f) },
        };

        /// <summary>木目が縦に通っている絵か。</summary>
        public static bool HasGrain(FurnitureSkin skin) => skin == FurnitureSkin.Mahogany || skin == FurnitureSkin.Oak;

        /// <summary>その大きさの面に貼る、絵の範囲。場所ごとにずらして、同じ模様が並ばないようにする。</summary>
        public static Rect Cut(FurnitureSkin skin, float width, float height, Vector3 place)
        {
            Rect area = Skins[skin];
            float w = Mathf.Clamp(Mathf.Round(width * DotsPerMeter), 1f, area.width), h = Mathf.Clamp(Mathf.Round(height * DotsPerMeter), 1f, area.height);
            float x = Mathf.Floor(Scatter(place, 12.9f) * (area.width - w)), y = Mathf.Floor(Scatter(place, 41.3f) * (area.height - h));
            return At(area.x + x, area.y + y, w, h);
        }

        private static float Scatter(Vector3 place, float seed) =>
            Mathf.Repeat(Mathf.Abs(Mathf.Sin(place.x * 7.1f + place.y * 3.7f + place.z * 5.3f + seed)) * 43.7f, 1f);

        private static Rect At(float x, float y, float width, float height) =>
            new Rect(x / Side, 1f - (y + height) / Side, width / Side, height / Side);
    }
}
