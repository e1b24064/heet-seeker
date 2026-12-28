using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>場面を隠す黒い板。会話の文字より後ろに置き、暗い画面でも文字が読めるようにする。</summary>
    [RequireComponent(typeof(Image))]
    public sealed class Curtain : MonoBehaviour
    {
        private Image _image;

        private void Awake()
        {
            _image = GetComponent<Image>();
            Cover(1f);
        }

        /// <summary>暗い画面から、場面を見せる。</summary>
        public IEnumerator Open(float seconds) => Fade(1f, 0f, seconds);

        /// <summary>場面を暗くする。</summary>
        public IEnumerator Close(float seconds) => Fade(0f, 1f, seconds);

        private IEnumerator Fade(float from, float to, float seconds)
        {
            for (float time = 0f; time < seconds; time += Time.deltaTime)
            {
                Cover(Mathf.Lerp(from, to, time / seconds));
                yield return null;
            }
            Cover(to);
        }

        private void Cover(float amount)
        {
            _image.color = new Color(0f, 0f, 0f, amount);
            _image.enabled = amount > 0f;
        }
    }
}
