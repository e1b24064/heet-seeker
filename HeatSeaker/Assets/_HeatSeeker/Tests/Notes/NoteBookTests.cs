using System.Collections.Generic;
using HeatSeeker.Notes;
using NUnit.Framework;

namespace HeatSeeker.Tests.Notes
{
    public sealed class NoteBookTests
    {
        private const string Text = "このファイルの説明\n\n# 一枚目\n@ 1959年\n\n始まり。\n\n続き。\n\n# 二枚目\r\n日付のない本文\r\n";

        private IReadOnlyList<Note> _notes;

        [SetUp]
        public void SetUp() => _notes = NoteBook.Parse(Text);

        [Test]
        public void 題名ごとに分かれる()
        {
            Assert.That(_notes.Count, Is.EqualTo(2));
            Assert.That(_notes[0].Title, Is.EqualTo("一枚目"));
            Assert.That(_notes[1].Title, Is.EqualTo("二枚目"));
        }

        [Test]
        public void 本文の途中の空いた行は残る()
        {
            Assert.That(_notes[0].Body, Is.EqualTo("始まり。\n\n続き。"));
        }

        [Test]
        public void 日付は本文に混ざらない()
        {
            Assert.That(_notes[0].Date, Is.EqualTo("1959年"));
        }

        [Test]
        public void 日付がなくても読める()
        {
            Assert.That(_notes[1].Date, Is.EqualTo(string.Empty));
            Assert.That(_notes[1].Body, Is.EqualTo("日付のない本文"));
        }
    }
}
