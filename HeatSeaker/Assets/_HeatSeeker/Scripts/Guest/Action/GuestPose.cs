namespace HeatSeeker.Guest
{
    /// <summary>Guestの動きの種類。名前は、AnimatorControllerの状態の名前と同じにする。</summary>
    public enum GuestPose
    {
        /// <summary>立ったまま、まったく動かない。</summary>
        Stand,
        /// <summary>上半身を動かさず、滑るように歩く。</summary>
        Glide,
        /// <summary>火に両手をかざす。</summary>
        WarmHands,
        /// <summary>裂けた口を前に突き出し、体を後ろに引きずるように追う。</summary>
        Chase
    }
}
