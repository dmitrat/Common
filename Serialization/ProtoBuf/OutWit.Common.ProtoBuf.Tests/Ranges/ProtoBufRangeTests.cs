using OutWit.Common.ProtoBuf.Messages;
using OutWit.Common.ProtoBuf.Ranges;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace OutWit.Common.ProtoBuf.Tests.Ranges
{
    [TestFixture]
    public class ProtoBufRangeTests
    {
        [Test]
        public void ConstructorTest()
        {
            var range = new ProtoBufRange<int>(1, 2);

            Assert.That(range.From, Is.EqualTo(1));
            Assert.That(range.To, Is.EqualTo(2));
        }

        [Test]
        public void IsTest()
        {
            var range1 = new ProtoBufRange<int>(1, 2);
            var range2 = new ProtoBufRange<int>(1, 2);

            Assert.That(range1.Is(range2), Is.True);

            range2 = new ProtoBufRange<int>(1, 3);
            Assert.That(range1.Is(range2), Is.False);

            range2 = new ProtoBufRange<int>(3, 2);
            Assert.That(range1.Is(range2), Is.False);
        }

        [Test]
        public void IsWithinToleranceTest()
        {
            var range = new ProtoBufRange<double>(1, 2);

            Assert.That(range.Is(new ProtoBufRange<double>(1.05, 1.95), 0.1), Is.True);
            Assert.That(range.Is(new ProtoBufRange<double>(1.05, 1.95), 0.01), Is.False);
            Assert.That(range.Is(new ProtoBufRange<double>(1, 2.5), 0.1), Is.False);
            Assert.That(range.Is(new ProtoBufRange<double>(0.5, 2), 0.1), Is.False);
            Assert.That(range.Is(new ProtoBufRange<double>(1, 2), 0), Is.True);
        }

        [Test]
        public void IsOfWhatHasNoToleranceIsExactTest()
        {
            var range = new ProtoBufRange<int>(1, 3);

            Assert.That(range.Is(new ProtoBufRange<int>(1, 3), 5), Is.True);
            Assert.That(range.Is(new ProtoBufRange<int>(1, 4), 5), Is.False);
        }

        [Test]
        public void CloneTest()
        {
            var range1 = new ProtoBufRange<int>(1, 2);

            var range2 = range1.Clone() as ProtoBufRange<int>;
            Assert.That(range2, Is.Not.Null);

            Assert.That(range1, Is.Not.SameAs(range2));
            Assert.That(range1.Is(range2), Is.True);
        }

        [Test]
        public void SerializationTest()
        {
            var range1 = new ProtoBufRange<int>(1, 2);

            var bytes = range1.ToProtoBytes();
            Assert.That(bytes, Is.Not.Null);
            
            var range2 = bytes.FromProtoBytes<ProtoBufRange<int>>();
            Assert.That(range2, Is.Not.Null);

            Assert.That(range1, Is.Not.SameAs(range2));
            Assert.That(range1.Is(range2), Is.True);
        }
    }
}
