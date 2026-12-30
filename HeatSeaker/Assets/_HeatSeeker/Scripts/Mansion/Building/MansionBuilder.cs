using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Core;
using HeatSeeker.Escape;
using HeatSeeker.Notes;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 始まった時に間取りを計算し、このオブジェクトの子に館を組み立てる。PlayerとGuestを、始まりの場所に立たせる。
    /// </summary>
    // WalkableAreaが歩ける範囲を作るより先に、床と壁を並べておく
    [DefaultExecutionOrder(-200)]
    [RequireComponent(typeof(WalkableArea))]
    public sealed class MansionBuilder : MonoBehaviour
    {
        [SerializeField, Tooltip("入れると、いつも下のシード値の館になる。同じ館で確かめたい時に使う")]
        private bool _usesFixedSeed;
        [SerializeField, Tooltip("「間取りを見る」の番号と同じ")] private int _seed;
        [SerializeField] private MansionParts _parts = new MansionParts();
        [Header("アイテムの数")]
        [SerializeField, Range(0, 6)] private int _firewoodCount = 4;
        [SerializeField, Range(0, 6), Tooltip("体温が満タンまで戻るので、めったに見つからない数にする")] private int _canCount = 1;
        [SerializeField, Range(0, 6), Tooltip("カイロ。違う部屋に1つずつ置く")] private int _warmerCount = 2;
        [SerializeField, Range(0, 6), Tooltip("ブランデーの瓶。違う部屋に1つずつ、酒があってもおかしくない部屋に置く")] private int _bottleCount = 2;
        [Header("割れた窓の寒さ（1秒に減る体温。%。ガレージは0.8）")]
        [SerializeField, Min(0f), Tooltip("部屋。中で部品を探す")] private float _coldRoomLoss = 0.5f;
        [SerializeField, Min(0f), Tooltip("廊下。通り抜けるだけなので、部屋より厳しくする")] private float _coldCorridorLoss = 1.2f;
        [Header("メモ")]
        [SerializeField, Tooltip("枚数を数えるために使う。どの言語も同じ枚数なので、Data/Notes_Japaneseを入れる")] private TextAsset _notes;
        [SerializeField, Range(0, 10), Tooltip("1回に置く枚数。読んでいない物から置く。全部で10枚なので、5枚なら2回で読み終わる")] private int _notesPerRun = 5;
        [Space]
        [SerializeField] private Transform _player;
        [SerializeField] private Transform _guest;

        /// <summary>今の館の間取り。</summary>
        public MansionPlan Plan { get; private set; }

        private void Awake()
        {
            Plan = MansionPlanner.Create(_usesFixedSeed ? _seed : Random.Range(0, int.MaxValue));

            FloorBuilder ground = BuildFloor("Ground", Plan.Ground, isGround: true);
            FloorBuilder upper = BuildFloor("Upper", Plan.Upper, isGround: false);
            SetUpEscape(ground.BuildGarage());
            ground.PlaceEntrance();

            WindowPlan windows = WindowPlanner.Create(Plan);
            gameObject.AddComponent<WindowScenery>().Show(Plan, windows);
            ground.PlaceWindows(windows.Ground, _coldRoomLoss, _coldCorridorLoss);
            upper.PlaceWindows(windows.Upper, _coldRoomLoss, _coldCorridorLoss);

            List<PlacedFurniture> groundFurniture = FurniturePlanner.Create(Plan.Ground, windows.Ground.Windows, Plan.Seed);
            List<PlacedFurniture> upperFurniture = FurniturePlanner.Create(Plan.Upper, windows.Upper.Windows, Plan.Seed);
            ILookup<RoomKind, ItemSpot> groundSpots = ground.PlaceFurniture(groundFurniture);
            ILookup<RoomKind, ItemSpot> upperSpots = upper.PlaceFurniture(upperFurniture);
            PlacedBody body = BodyPlanner.Create(Plan.Seed,
                new BodyPlanner.Floor(Plan.Ground, windows.Ground.Windows, groundFurniture),
                new BodyPlanner.Floor(Plan.Upper, windows.Upper.Windows, upperFurniture));
            if (body != null) (body.IsUpper ? upper : ground).PlaceBody(body);

            List<PlannedItem> items = ItemPlanner.Create(Plan.Seed, windows.ColdRoom, _firewoodCount, _canCount, _warmerCount, _bottleCount);
            List<PlannedNote> notes = PlanNotes(items);
            var placer = new ItemPlacer(_parts, Plan.Seed);
            placer.Place(items, notes, groundSpots);
            placer.Place(items, notes, upperSpots);
            PlaceCharacters();
            // 作ったばかりの当たり判定は、次の物理の計算まで元の場所にある。歩ける範囲を作る前に反映する
            Physics.SyncTransforms();
        }

        private List<PlannedNote> PlanNotes(IReadOnlyCollection<PlannedItem> items)
        {
            if (!NoteFeature.IsOn) return new List<PlannedNote>();

            List<int> unread = NoteRecord.FindUnread(NoteBook.Parse(_notes.text).Count);
            return NotePlanner.Create(Plan.Seed, unread, _notesPerRun, items);
        }

        private FloorBuilder BuildFloor(string floorName, FloorPlan plan, bool isGround)
        {
            Transform floor = new GameObject(floorName).transform;
            floor.SetParent(transform, false);
            floor.localPosition = Vector3.up * (isGround ? 0f : RoomCatalog.FloorHeight);
            var builder = new FloorBuilder(floor, _parts, plan, isGround);
            builder.Build();
            return builder;
        }

        private void SetUpEscape(EscapeEnding snowcat) =>
            snowcat.SetUp(_player.GetComponent<PlayerInputReader>(), _player.GetComponent<PlayerTemperature>(), _guest.gameObject);

        // Playerは玄関を入った所。Guestは2階の奥で、一番遠い
        private void PlaceCharacters()
        {
            _player.SetPositionAndRotation(CenterOf(Plan.Ground.StartCell, 0f), transform.rotation);

            Vector2Int farthest = Plan.Upper.Corridor[Plan.Upper.Corridor.Count - 1];
            _guest.SetPositionAndRotation(CenterOf(farthest, RoomCatalog.FloorHeight), transform.rotation);
        }

        private Vector3 CenterOf(Vector2Int cell, float height) =>
            transform.TransformPoint(new Vector3((cell.x + 0.5f) * RoomCatalog.CellSize, height, (cell.y + 0.5f) * RoomCatalog.CellSize));

#if UNITY_EDITOR
        private GUIStyle _style;

        // 今いる部屋とシード値を画面に出す。開発用で、完成版には出ない
        private void OnGUI()
        {
            if (!DebugOverlay.IsVisible) return;

            if (_style == null) _style = new GUIStyle(GUI.skin.label) { fontSize = 24 };
            RoomKind room = Plan.FindRoom(transform.InverseTransformPoint(_player.position), out int floor);
            GUI.Label(new Rect(140f, 232f, 800f, 50f), $"{floor}階 {room}　シード値：{Plan.Seed}", _style);
        }
#endif
    }
}
