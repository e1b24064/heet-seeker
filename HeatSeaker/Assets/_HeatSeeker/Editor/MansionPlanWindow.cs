using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>計算した間取りを、シーンに並べる前に図で見る。</summary>
    public sealed class MansionPlanWindow : EditorWindow
    {
        private const float HeaderHeight = 48f;
        private const float Margin = 12f;
        private const float WallThickness = 2f;
        private const float DoorThickness = 6f;
        private const float DoorLength = 0.76f;

        private static readonly Color CorridorColor = new Color(0.93f, 0.9f, 0.84f);
        private static readonly Color RoomColor = Color.white;
        private static readonly Color FireplaceColor = new Color(1f, 0.83f, 0.74f);
        private static readonly Color StairsColor = new Color(0.8f, 0.8f, 0.8f);
        private static readonly Color FurnitureColor = new Color(0.62f, 0.52f, 0.42f);
        private static readonly Color WallColor = new Color(0.2f, 0.2f, 0.2f);

        private static readonly Dictionary<DoorKind, Color> DoorColors = new Dictionary<DoorKind, Color>
        {
            { DoorKind.Open, new Color(0.6f, 0.6f, 0.6f) },
            { DoorKind.Normal, new Color(0.23f, 0.62f, 0.29f) },
            { DoorKind.Frozen, new Color(0.18f, 0.56f, 0.88f) },
            { DoorKind.Locked, new Color(0.88f, 0.6f, 0f) },
            { DoorKind.Boarded, new Color(0.5f, 0.28f, 0.12f) },
        };

        private static readonly Dictionary<RoomKind, string> Names = new Dictionary<RoomKind, string>
        {
            { RoomKind.EntranceHall, "玄関ホール" }, { RoomKind.DiningRoom, "食堂" }, { RoomKind.Kitchen, "厨房" },
            { RoomKind.DrawingRoom, "応接間" }, { RoomKind.StorageRoom, "物置" }, { RoomKind.Garage, "ガレージ" },
            { RoomKind.Study, "書斎" }, { RoomKind.TrophyRoom, "剥製の部屋" }, { RoomKind.MasterBedroom, "主寝室" },
            { RoomKind.Bathroom, "浴室" }, { RoomKind.GuestRoom, "客室" }, { RoomKind.FrontStairs, "階段" },
            { RoomKind.BackStairs, "階段" },
        };

        [SerializeField] private int _seed;

        private MansionPlan _plan;
        private List<PlacedFurniture> _groundFurniture;
        private List<PlacedFurniture> _upperFurniture;
        private GUIStyle _nameStyle;

        [MenuItem("HeatSeeker/間取りを見る")]
        private static void Open() => GetWindow<MansionPlanWindow>("間取り");

        private void OnGUI()
        {
            EditorGUILayout.BeginHorizontal();
            _seed = EditorGUILayout.IntField("シード値", _seed);
            if (GUILayout.Button("前へ")) _seed--;
            if (GUILayout.Button("次へ")) _seed++;
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.LabelField("緑：普通　青：凍った　橙：鍵　茶：打ち付けた　灰：扉なし　薄い赤の部屋：暖炉");

            if (_plan == null || _plan.Seed != _seed) Create();

            float halfWidth = position.width / 2f;
            float height = position.height - HeaderHeight;
            RectInt bounds = CalculateBounds();
            DrawFloor(_plan.Ground, _groundFurniture, "1階", bounds, new Rect(0f, HeaderHeight, halfWidth, height));
            DrawFloor(_plan.Upper, _upperFurniture, "2階", bounds, new Rect(halfWidth, HeaderHeight, halfWidth, height));
        }

        private void Create()
        {
            _plan = MansionPlanner.Create(_seed);
            _groundFurniture = FurniturePlanner.Create(_plan.Ground, _seed);
            _upperFurniture = FurniturePlanner.Create(_plan.Upper, _seed);
        }

        private void DrawFloor(FloorPlan floor, List<PlacedFurniture> furniture, string title, RectInt bounds, Rect panel)
        {
            float cell = Mathf.Min((panel.width - Margin * 2f) / bounds.width, (panel.height - Margin * 2f) / bounds.height);
            // 画面は下へ行くほどyが大きいので、左下ではなく、奥の左の角を基準にする
            var corner = new Vector2(panel.x + Margin, panel.y + Margin);
            var origin = new Vector2Int(bounds.xMin, bounds.yMax);

            foreach (Vector2Int part in floor.Corridor)
                EditorGUI.DrawRect(ToScreen(new RectInt(part.x, part.y, 1, 1), origin, corner, cell), CorridorColor);

            foreach (KeyValuePair<RoomKind, RectInt> room in floor.Rooms)
            {
                Rect outer = ToScreen(room.Value, origin, corner, cell);
                EditorGUI.DrawRect(outer, WallColor);
                EditorGUI.DrawRect(new Rect(outer.x + WallThickness, outer.y + WallThickness,
                    outer.width - WallThickness * 2f, outer.height - WallThickness * 2f), ColorOf(room.Key));
            }

            foreach (PlacedFurniture piece in furniture)
            {
                Rect area = piece.Area;
                EditorGUI.DrawRect(new Rect(
                    corner.x + (area.xMin / RoomCatalog.CellSize - origin.x) * cell,
                    corner.y + (origin.y - area.yMax / RoomCatalog.CellSize) * cell,
                    area.width / RoomCatalog.CellSize * cell, area.height / RoomCatalog.CellSize * cell), FurnitureColor);
            }
            foreach (KeyValuePair<RoomKind, RectInt> room in floor.Rooms)
                GUI.Label(ToScreen(room.Value, origin, corner, cell), Names[room.Key], NameStyle());

            foreach (Doorway door in floor.Doors)
            {
                Rect a = ToScreen(new RectInt(door.Cell.x, door.Cell.y, 1, 1), origin, corner, cell);
                Rect b = ToScreen(new RectInt(door.BeyondCell.x, door.BeyondCell.y, 1, 1), origin, corner, cell);
                Vector2 middle = (a.center + b.center) * 0.5f;
                bool isSideways = door.Cell.y == door.BeyondCell.y;
                float width = isSideways ? DoorThickness : cell * DoorLength;
                float length = isSideways ? cell * DoorLength : DoorThickness;
                EditorGUI.DrawRect(new Rect(middle.x - width / 2f, middle.y - length / 2f, width, length),
                    DoorColors[door.Kind]);
            }

            GUI.Label(new Rect(panel.x + Margin, panel.y, 60f, 20f), title);
        }

        private static Rect ToScreen(RectInt area, Vector2Int origin, Vector2 corner, float cell) => new Rect(
            corner.x + (area.xMin - origin.x) * cell, corner.y + (origin.y - area.yMax) * cell,
            area.width * cell, area.height * cell);

        // 1階と2階を同じ大きさ、同じ位置で並べて見比べる
        private RectInt CalculateBounds()
        {
            List<RectInt> areas = _plan.Ground.Rooms.Values.Concat(_plan.Upper.Rooms.Values).ToList();
            int xMin = areas.Min(area => area.xMin);
            int yMin = areas.Min(area => area.yMin);
            int yMax = Mathf.Max(areas.Max(area => area.yMax), _plan.Ground.Corridor.Max(part => part.y) + 1);
            return new RectInt(xMin, yMin, areas.Max(area => area.xMax) - xMin, yMax - yMin);
        }

        private GUIStyle NameStyle()
        {
            if (_nameStyle == null)
            {
                _nameStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
                _nameStyle.normal.textColor = Color.black;
            }
            return _nameStyle;
        }

        private static Color ColorOf(RoomKind room) =>
            RoomCatalog.IsStairs(room) ? StairsColor : RoomCatalog.HasFireplace(room) ? FireplaceColor : RoomColor;
    }
}
