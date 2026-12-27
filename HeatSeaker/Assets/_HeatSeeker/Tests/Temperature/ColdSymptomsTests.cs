using HeatSeeker.Temperature;
using NUnit.Framework;

namespace HeatSeeker.Tests.Temperature
{
    public sealed class ColdSymptomsTests
    {
        [Test]
        public void 暖かい間は何も出ない()
        {
            ColdSymptoms symptoms = ColdSymptoms.At(80f, isInColdAir: false);

            Assert.That(symptoms.Tint + symptoms.Breath + symptoms.Frost + symptoms.Tremble + symptoms.Narrowing,
                Is.EqualTo(0f));
        }

        [Test]
        public void 体温75を切ると息だけが先に白くなる()
        {
            ColdSymptoms symptoms = ColdSymptoms.At(70f, isInColdAir: false);

            Assert.That(symptoms.Breath, Is.GreaterThan(0.3f));
            Assert.That(symptoms.Frost, Is.EqualTo(0f));
        }

        [Test]
        public void 体温50を切ると霜と震えが出る()
        {
            ColdSymptoms symptoms = ColdSymptoms.At(45f, isInColdAir: false);

            Assert.That(symptoms.Frost, Is.GreaterThan(0.1f));
            Assert.That(symptoms.Tremble, Is.GreaterThan(0f));
            Assert.That(symptoms.Narrowing, Is.EqualTo(0f));
        }

        [Test]
        public void 体温25を切ると視界が狭くなる()
        {
            Assert.That(ColdSymptoms.At(10f, isInColdAir: false).Narrowing, Is.GreaterThan(0.5f));
        }

        [Test]
        public void 画面の全部が凍るのは凍死した時だけ()
        {
            Assert.That(ColdSymptoms.At(0.1f, isInColdAir: false).Frost, Is.LessThan(0.7f));
            Assert.That(ColdSymptoms.At(0f, isInColdAir: false).Frost, Is.EqualTo(1f));
        }

        [Test]
        public void 冷気に入ると体温が高くても症状が出る()
        {
            ColdSymptoms symptoms = ColdSymptoms.At(100f, isInColdAir: true);

            Assert.That(symptoms.Breath, Is.GreaterThan(0.5f));
            Assert.That(symptoms.Frost, Is.GreaterThan(0.1f));
        }
    }
}
