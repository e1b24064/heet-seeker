using HeatSeeker.Core.BehaviourTrees;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 記憶を読んで、次に何をするかを決める。上に書いたものほど優先する。
    /// シーンがなくてもテストできる。
    /// </summary>
    public sealed class GuestDecision
    {
        public const string Stunned = "怯んでいる";
        public const string Grab = "捕まえている";
        public const string WarmHands = "暖炉で暖まる";
        public const string Chase = "追う";
        public const string Search = "探す";
        public const string Wander = "彷徨う";

        private readonly BehaviourTree _tree;

        /// <summary>今している行動の名前。</summary>
        public string Current => _tree.RunningActionName;

        public GuestDecision(GuestMemory memory, GuestBehaviours behaviours)
        {
            _tree = new BehaviourTree(new Selector(
                new Sequence(
                    new Condition(() => memory.IsStunned),
                    new ActionNode(Stunned, behaviours.Stunned)),
                new Sequence(
                    new Condition(() => memory.IsGrabbingPlayer),
                    new ActionNode(Grab, behaviours.Grab)),
                // 欲しいのは人ではなく熱なので、火の点いた暖炉を先に選ぶ
                new Sequence(
                    new Condition(() => memory.IsFireplaceBurning && !memory.IsDistractedByPlayer),
                    new ActionNode(WarmHands, behaviours.WarmHands)),
                new Sequence(
                    new Condition(() => memory.KnowsWherePlayerIs),
                    new ActionNode(Chase, behaviours.Chase)),
                new Sequence(
                    new Condition(() => memory.HasLastKnownPosition),
                    new ActionNode(Search, behaviours.Search)),
                new ActionNode(Wander, behaviours.Wander)));
        }

        public void Tick(float deltaTime) => _tree.Tick(deltaTime);

        /// <summary>今の行動を終わらせる。</summary>
        public void Stop() => _tree.Stop();
    }
}
