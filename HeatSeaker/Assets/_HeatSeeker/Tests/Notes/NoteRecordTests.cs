using System;
using System.Linq;
using HeatSeeker.Notes;
using NUnit.Framework;

namespace HeatSeeker.Tests.Notes
{
    public sealed class NoteRecordTests
    {
        private const int Count = 4;

        [Test]
        public void 脱出するまでは最後の一枚を置かない()
        {
            Check(number => false, false, 0, 1, 2);
            Check(number => number < 3, false);
        }

        [Test]
        public void 脱出した後は最後の一枚も置く()
        {
            Check(number => number < 3, true, 3);
        }

        [Test]
        public void 読んだ物は置かない()
        {
            Check(number => number == 1, true, 0, 2, 3);
        }

        private static void Check(Func<int, bool> isRead, bool hasEscaped, params int[] expected) =>
            Assert.That(NoteRecord.FindUnread(Count, isRead, hasEscaped).SequenceEqual(expected), Is.True);
    }
}
