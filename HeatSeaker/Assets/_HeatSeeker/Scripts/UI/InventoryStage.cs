using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 手のメニューの間だけ、カメラに手だけを映して、後ろを黒くする。Main Cameraに付ける。
    /// 時間は止まらないので、閉じた瞬間に元の景色へ戻す。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class InventoryStage : MonoBehaviour
    {
        /// <summary>手と、手に載せた物を置くレイヤー。もともとUnityにあるUIのレイヤーを使う。</summary>
        public const int HandLayer = 5;

        [SerializeField] private Color _background = new Color(0.012f, 0.013f, 0.016f);
        [SerializeField, Tooltip("手のメニューの画面。これ以外の表示を隠す")] private Canvas _menu;

        private Camera _camera;
        private int _worldMask;
        private CameraClearFlags _worldFlags;
        private Color _worldColor;
        private List<Canvas> _others;
        private bool _isAlone;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _worldMask = _camera.cullingMask;
            _worldFlags = _camera.clearFlags;
            _worldColor = _camera.backgroundColor;
        }

        private void OnDisable() => ShowOnlyHand(false);

        /// <param name="isAlone">手だけを見せるか。falseなら、普段の景色に戻す</param>
        public void ShowOnlyHand(bool isAlone)
        {
            if (isAlone == _isAlone) return;

            _isAlone = isAlone;
            _camera.cullingMask = isAlone ? 1 << HandLayer : _worldMask;
            _camera.clearFlags = isAlone ? CameraClearFlags.SolidColor : _worldFlags;
            _camera.backgroundColor = isAlone ? _background : _worldColor;

            if (_others == null) _others = FindOthers();
            foreach (Canvas other in _others)
                if (other != null) other.enabled = !isAlone;
        }

        // 体温計、照準など、同じシーンにある表示。ポーズやGAME OVERは、シーンをまたぐ別の画面なので入らない
        private List<Canvas> FindOthers() => FindObjectsOfType<Canvas>()
            .Where(canvas => canvas != _menu && canvas.isRootCanvas && canvas.gameObject.scene == gameObject.scene).ToList();
    }
}
