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

        public ItemKind Kind => _kind;

        /// <summary>名前の文章を探すための名前。</summary>
        public string NameKey { get; private set; }

        public GameObject Model => _model;
        public WorldItem Placed => _placed;

        /// <summary>暖炉で温めると変わる物。温められなければnull。</summary>
        public ItemData Heated => _heated;

        public Vector3 HoldPosition => _holdPosition;
        public Vector3 HoldAngles => _holdAngles;

        // 毎フレーム読まれるので、文字のつなぎ合わせは最初に済ませておく
        private void OnEnable() => NameKey = TextKeys.ItemPrefix + _kind;

        private void OnValidate() => NameKey = TextKeys.ItemPrefix + _kind;
    }
}
