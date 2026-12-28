using HeatSeeker.Core;
using HeatSeeker.Flow;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>館に入ってから、除雪車に乗るまでにかかった時間を出す。脱出せずにこの画面を開いた時は、何も出さない。</summary>
    [RequireComponent(typeof(Text))]
    public sealed class ClearTimeText : MonoBehaviour
    {
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;

        private void Start()
        {
            GameFlowRunner runner = GameFlowRunner.Current;
            float? seconds = runner == null || runner.Flow == null ? null : runner.Flow.ClearSeconds;
            GetComponent<Text>().text = seconds == null
                ? string.Empty
                : string.Format(_texts.Get(TextKeys.ClearTime), ClearTime.Format(seconds.Value));
        }
    }
}
