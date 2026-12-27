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

        [Header("手に持った時（カメラから見た位置と向き）")]
        [SerializeField, Tooltip("xが右、yが上、zが奥（m）")]
        private Vector3 _holdPosition = new Vector3(0.2f, -0.2f, 0.45f);
        [SerializeField] private Vector3 _holdAngles;

        public ItemKind Kind => _kind;
        public GameObject Model => _model;
        public WorldItem Placed => _placed;
        public Vector3 HoldPosition => _holdPosition;
        public Vector3 HoldAngles => _holdAngles;
    }
}
