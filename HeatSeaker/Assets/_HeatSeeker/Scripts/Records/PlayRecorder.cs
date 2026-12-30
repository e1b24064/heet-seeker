using HeatSeeker.Escape;
using HeatSeeker.Items;
using HeatSeeker.Mansion;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Records
{
    /// <summary>
    /// 館で遊んでいる間の出来事を聞いて、記録に残す。難しさを決める時の手がかりにする。
    /// 遊びには何も影響しない。
    /// </summary>
    public sealed class PlayRecorder : MonoBehaviour
    {
        private readonly PlayRecord _record = new PlayRecord();
        private PlayerTemperature _temperature;
        private PlayerCapture _capture;
        private Transform _mansion;
        private MansionPlan _plan;
        private float _startTime;
        private bool _isRecording;

        // やめた時は、先にPlayerが消えていることがあるので、最後の様子を覚えておく
        // 館の中での場所
        private Vector3 _position;
        private int _percent;
        private float _seconds;

        /// <summary>記録を始める。</summary>
        public void Begin(PlayerTemperature temperature)
        {
            _temperature = temperature;
            _capture = temperature.GetComponent<PlayerCapture>();
            // 確認用のシーンには、館がない
            var mansion = FindObjectOfType<MansionBuilder>();
            if (mansion != null)
            {
                _mansion = mansion.transform;
                _plan = mansion.Plan;
            }
            _startTime = Time.time;
            _isRecording = true;
            Look();

            var items = temperature.GetComponent<PlayerItems>();
            items.PickedUp += OnPickedUp;
            items.Used += OnUsed;
            _capture.Caught += OnCaught;
            _capture.BrokeFree += OnBrokeFree;
            _temperature.Frozen += OnFrozen;
            foreach (Snowcat snowcat in Snowcat.All) snowcat.Departed += OnDeparted;

            string seed = _plan != null ? $"　館の番号 {_plan.Seed}" : "";
            RecordFile.Append("", $"■ {RecordFile.BeginAttempt()}回目{seed}");
            Write("館に入った");
        }

        private void LateUpdate()
        {
            if (_isRecording) Look();
        }

        // タイトルに戻った時と、ゲームを閉じた時
        private void OnDestroy() => End(PlayOutcome.Quit);

        private void OnPickedUp(ItemKind item)
        {
            Look();
            Write(_record.PickUp(item, _seconds));
        }

        private void OnUsed(ItemKind item)
        {
            Look();
            Write(_record.Use(item));
        }

        private void OnCaught()
        {
            Look();
            Write(_record.Catch());
        }

        private void OnBrokeFree()
        {
            Look();
            Write(_record.BreakFree());
        }

        private void OnFrozen()
        {
            Look();
            End(_capture.IsCaught ? PlayOutcome.Drained : PlayOutcome.FrozeToDeath);
        }

        private void OnDeparted()
        {
            Look();
            End(PlayOutcome.Escaped);
        }

        private void Look()
        {
            Vector3 position = _temperature.transform.position;
            _position = _mansion != null ? _mansion.InverseTransformPoint(position) : position;
            _percent = _temperature.WholePercent;
            _seconds = Time.time - _startTime;
        }

        private void Write(string happening)
        {
            if (_isRecording) RecordFile.Append(PlayRecord.FormatLine(_seconds, FindPlace(), _percent, happening));
        }

        private void End(PlayOutcome outcome)
        {
            if (!_isRecording) return;

            Write(RecordWords.Of(outcome));
            _isRecording = false;
            RecordFile.Append("--- まとめ ---");
            RecordFile.Append(_record.Summarize(outcome, _seconds, RecordFile.AddTime(_seconds), FindPlace()));
        }

        private string FindPlace()
        {
            if (_plan == null) return RecordWords.Of(RoomKind.None);

            RoomKind room = _plan.FindRoom(_position, out int floor);
            return $"{floor}階 {RecordWords.Of(room)}";
        }
    }
}
