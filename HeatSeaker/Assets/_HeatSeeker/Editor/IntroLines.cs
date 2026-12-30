using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Conversations;
using HeatSeeker.Core;

namespace HeatSeeker.Editor
{
    /// <summary>導入の、車内の会話の英文と演出の合図。</summary>
    internal static class IntroLines
    {
        /// <summary>セリフ1つぶん。</summary>
        internal readonly struct Line
        {
            public readonly string Speaker;
            public readonly string Text;
            public readonly ConversationCue Cue;
            public readonly float Pause;

            public Line(string speaker, string text, ConversationCue cue = ConversationCue.None, float pause = 0f)
            {
                Speaker = speaker;
                Text = text;
                Cue = cue;
                Pause = pause;
            }
        }

        private const string Bob = TextKeys.SpeakerBob;
        private const string Daniel = TextKeys.SpeakerDaniel;

        public static readonly Line[] InCar =
        {
            new Line(Bob, "You awake, Cole?"),
            new Line(Bob, "Say something. This road's putting me to sleep."),
            new Line(Daniel, "How much farther?", ConversationCue.Reveal, 3.4f),
            new Line(Bob, "Ten minutes. If there's still a road."),
            new Line(Bob, "Midnight, in a blizzard. All for one old man who won't pick up his phone.", ConversationCue.LookAtDriver, 1.3f),
            new Line(Daniel, "Voss."),
            new Line(Bob, "The great Mr. Voss. Called the office earlier tonight. Line went dead halfway through.", ConversationCue.LightCigarette, 3f),
            new Line(Daniel, "Storm took the line down."),
            new Line(Bob, "That's what the office said. Funny thing, though."),
            new Line(Bob, "The girl who took the call said she heard this... I don't know. Like teeth chattering, or something."),
            new Line(Daniel, "So he was cold.", ConversationCue.FallSilent, 1.8f),
            new Line(Bob, "That's what I said. But she swears Voss was talking the whole time."),
            new Line(Bob, "You know what they say about that house?", pause: 3f),
            new Line(Daniel, "No."),
            new Line(Bob, "They say a few people went up there and never came back. Two years ago, even the caretaker went missing."),
            new Line(Daniel, "People get lost in the snow."),
            new Line(Bob, "Yeah. That's probably all it is."),
            new Line(Bob, "Still wouldn't catch me spending the night up there.", ConversationCue.LookAtRoad, 4f),
            new Line(Daniel, "Thanks, Bob."),
        };

        /// <summary>車を降りる前。車を上から見ている。</summary>
        public static readonly Line[] Arrival =
        {
            new Line(Bob, "Here we are.", pause: 0.6f),
            new Line(Daniel, "No lights."),
            new Line(Bob, "Power's out, then. There should be a flashlight just inside the front door."),
            new Line(Daniel, "You're not coming in?"),
            new Line(Bob, "Hey, I said I'd give you a ride. If I don't head back now, I'll get snowed in. Nobody's getting up here till morning."),
            new Line(Bob, "Try to stay warm, Cole.", pause: 1.4f),
        };

        /// <param name="number">台本の通し番号。1から数える</param>
        public static string KeyOf(int number) => $"{TextKeys.IntroLinePrefix}{number:00}";

        /// <summary>文章の一覧に書く物。</summary>
        public static Dictionary<string, string> Texts()
        {
            var texts = new Dictionary<string, string>
            {
                { Bob, "Bob" },
                { Daniel, "Daniel" },
                { TextKeys.SkipHint, "[Hold Space] Skip" },
            };
            int number = 1;
            foreach (Line line in InCar.Concat(Arrival)) texts[KeyOf(number++)] = line.Text;
            return texts;
        }
    }
}
