using System;
using HeatSeeker.Escape;
using HeatSeeker.Fire;
using HeatSeeker.Items;
using HeatSeeker.Notes;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>館を組み立てる材料。</summary>
    [Serializable]
    public sealed class MansionParts
    {
        [Header("見た目")]
        [Tooltip("内装の素材。InteriorSurfaceの番号順に並べる")] public Material[] Interior = Array.Empty<Material>();
        [Tooltip("壁と天井の箱。影だけに使う")] public Material Wall;
        [Tooltip("床の箱。影だけに使う")] public Material Floor;
        [Tooltip("ガレージの床")] public Material Concrete;

        [Header("扉。どれも、前（青い矢印）へ通り抜ける向きに作る")]
        public GameObject Door;
        public GameObject FrozenDoor;
        public GameObject LockedDoor;
        [Tooltip("前が廊下を向く")] public GameObject BoardedDoor;

        [Space]
        public Fireplace Fireplace;
        [Tooltip("種類の番号順に並べる")] public GameObject[] Furniture = Array.Empty<GameObject>();

        [Header("ガレージ")]
        public EscapeEnding Snowcat;
        [Tooltip("壊れたシャッターと、床、天井、雪、小物。前が部屋の内側を向く")] public GameObject Shutter;
        [Tooltip("ガレージの壁の、内側の見た目")] public Material GarageWall;

        [Header("玄関ホール")]
        [Tooltip("入ってきた扉の内側。前が部屋の内側を向く")] public GameObject FrontDoor;
        [Tooltip("割れて床に落ちている懐中電灯")] public GameObject Flashlight;
        [Tooltip("電気のスイッチ。前が部屋の内側を向く")] public GameObject LightSwitch;

        [Header("窓。前が部屋の内側を向く")]
        public MansionWindow Window;
        public MansionWindow BrokenWindow;
        [Tooltip("サンルームの、床の近くから天井まである窓")] public MansionWindow TallWindow;
        public MansionWindow BrokenTallWindow;

        [Header("遺体")]
        [Tooltip("ヴォス。前（青い矢印）に足を向けて、仰向けに倒れている")] public GameObject Voss;

        [Header("アイテム")]
        public ItemData[] Items = Array.Empty<ItemData>();
        public WorldNote Note;

        public MansionWindow WindowOf(in PlacedWindow window)
        {
            if (window.IsTall) return window.IsBroken ? BrokenTallWindow : TallWindow;
            return window.IsBroken ? BrokenWindow : Window;
        }

        /// <summary>扉のない出入り口ではnull。</summary>
        public GameObject DoorOf(DoorKind kind)
        {
            switch (kind)
            {
                case DoorKind.Normal: return Door;
                case DoorKind.Frozen: return FrozenDoor;
                case DoorKind.Locked: return LockedDoor;
                case DoorKind.Boarded: return BoardedDoor;
                default: return null;
            }
        }
    }
}
