using System;
using HeatSeeker.Core;
using UnityEngine;

namespace HeatSeeker.Items
{
    /// <summary>
    /// アイテム1種類ぶんの、変わらないデータ。持っているかどうかはInventoryが受け持つ。
    /// </summary>
    [CreateAssetMenu(menuName = "HeatSeeker/Item", fileName = "Item")]
    public sealed class ItemData : ScriptableObject
    {
        [SerializeField] private ItemKind _kind;
        [SerializeField, Tooltip("見た目だけのプレハブ。手に持つ時に使う")]
        private GameObject _model;
        [SerializeField, Tooltip("部屋に置いた時のプレハブ")]
        private WorldItem _placed;

        [SerializeField, Tooltip("暖炉で温めると変わる物。温められない物は空のままにする")]
        private ItemData _heated;

        [Header("手に持った時（カメラから見た位置と向き）")]
        [SerializeField, Tooltip("xが右、yが上、zが奥（m）")]
        private Vector3 _holdPosition = new Vector3(0.2f, -0.2f, 0.45f);
        [SerializeField] private Vector3 _holdAngles;

        [NonSerialized] private string _nameKey;
        [NonSerialized] private string _aboutKey;

        public ItemKind Kind => _kind;

        /// <summary>名前の文章を探すための名前。ファイル名から決まるので、鍵ごとに別の名前を付けられる。</summary>
        public string NameKey
        {
            get
            {
                // 毎フレーム読まれるので、文字のつなぎ合わせは1回で済ませる
                if (_nameKey == null) _nameKey = TextKeys.ItemPrefix + name;
                return _nameKey;
            }
        }

        /// <summary>説明の文章を探すための名前。</summary>
        public string AboutKey
        {
            get
            {
                if (_aboutKey == null) _aboutKey = NameKey + TextKeys.AboutSuffix;
                return _aboutKey;
            }
        }

        public GameObject Model => _model;
        public WorldItem Placed => _placed;

        /// <summary>暖炉で温めると変わる物。温められなければnull。</summary>
        public ItemData Heated => _heated;

        public Vector3 HoldPosition => _holdPosition;
        public Vector3 HoldAngles => _holdAngles;
    }
}
