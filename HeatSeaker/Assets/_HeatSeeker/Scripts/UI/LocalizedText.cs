using HeatSeeker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>決まった文章を、文章の一覧から取り出して出す。</summary>
    [RequireComponent(typeof(Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;
        [SerializeField, Tooltip("出す文章の名前（TextKeys）")] private string _key;

        private void OnEnable() => GetComponent<Text>().text = _texts.Get(_key);
    }
}
