using HeatSeeker.Ending;
using NUnit.Framework;

namespace HeatSeeker.Tests.Ending
{
    public sealed class CreditTextTests
    {
        [Test]
        public void 題名と見出しだけに_飾りが付く()
        {
            string text = CreditText.Format("# GAME\n## SOUND\nKenney");
            Assert.That(text, Is.EqualTo("<size=48>GAME</size>\n<color=#7F93B0>SOUND</color>\nKenney"));
        }

        [Test]
        public void 空の行は残り_最後の改行は消える()
        {
            Assert.That(CreditText.Format("a\r\n\r\nb\r\n"), Is.EqualTo("a\n\nb"));
        }
    }
}
