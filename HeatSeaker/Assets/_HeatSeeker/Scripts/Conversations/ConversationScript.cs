using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Conversations
{
    /// <summary>会話の台本。文章そのものはTextTableにあり、ここには名前だけを書く。</summary>
    [CreateAssetMenu(menuName = "HeatSeeker/Conversation Script", fileName = "Conversation")]
    public sealed class ConversationScript : ScriptableObject
    {
        [SerializeField] private Line[] _lines = Array.Empty<Line>();

        public IReadOnlyList<Line> Lines => _lines;

        /// <summary>セリフ1つ。</summary>
        [Serializable]
        public struct Line
        {
            [Tooltip("話す人の名前（TextTableのKey）")] public string SpeakerKey;
            [Tooltip("セリフ（TextTableのKey）")] public string TextKey;
            [Tooltip("このセリフの番が来た時に、場面で起こすこと")] public ConversationCue Cue;
            [Min(0f), Tooltip("文字が出るまでに空ける秒数")] public float Pause;
        }
    }
}
