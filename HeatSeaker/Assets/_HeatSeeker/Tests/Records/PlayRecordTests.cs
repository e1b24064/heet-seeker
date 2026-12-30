using System.Linq;
using HeatSeeker.Items;
using HeatSeeker.Records;
using NUnit.Framework;

namespace HeatSeeker.Tests.Records
{
    public sealed class PlayRecordTests
    {
        private PlayRecord _record;

        [SetUp]
        public void SetUp() => _record = new PlayRecord();

        [Test]
        public void 使った数を_種類ごとに数える()
        {
            _record.Use(ItemKind.Firewood);
            _record.Use(ItemKind.Firewood);
            _record.Use(ItemKind.HandWarmer);

            Assert.That(Summary(), Does.Contain("薪 2、缶コーヒー 0、カイロ 1"));
        }

        [Test]
        public void 部品は_初めて拾った時刻を_早い順に残す()
        {
            _record.PickUp(ItemKind.DriveBelt, 200f);
            _record.PickUp(ItemKind.Battery, 65f);
            // 置いて、もう一度拾った
            _record.PickUp(ItemKind.Battery, 300f);

            Assert.That(Summary(), Does.Contain("2/4（バッテリー 01:05、駆動ベルト 03:20）"));
        }

        [Test]
        public void 部品でない物は_部品の数に入れない()
        {
            _record.PickUp(ItemKind.Firewood, 10f);

            Assert.That(Summary(), Does.Contain("拾った部品：0/4"));
        }

        [Test]
        public void 捕まった回数と_振り払った回数を_分けて数える()
        {
            _record.Catch();
            _record.BreakFree();
            _record.Catch();

            Assert.That(Summary(), Does.Contain("捕まった回数：2（振り払ったのは 1）"));
        }

        [Test]
        public void 出来事の行には_時刻と場所と体温が入る()
        {
            Assert.That(PlayRecord.FormatLine(65f, "2階 書斎", 71, _record.Catch()), Is.EqualTo("01:05　2階 書斎　体温71%　Guestに捕まった"));
        }

        private string Summary() =>
            string.Join("\n", _record.Summarize(PlayOutcome.Drained, 500f, 900f, "1階 廊下").ToArray());
    }
}
