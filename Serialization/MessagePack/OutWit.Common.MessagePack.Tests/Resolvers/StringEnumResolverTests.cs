using MessagePack;
using MessagePack.Resolvers;
using NUnit.Framework;
using OutWit.Common.Enums;
using OutWit.Common.MessagePack.Resolvers;
using OutWit.Common.MessagePack.Tests.Utils;

namespace OutWit.Common.MessagePack.Tests.Resolvers
{
    [TestFixture]
    public class StringEnumResolverTests
    {
        #region Constants

        private static readonly MessagePackSerializerOptions OPTIONS = MessagePackSerializerOptions.Standard.WithResolver(
            CompositeResolver.Create(StringEnumResolver.Instance, StandardResolver.Instance));

        #endregion

        #region Formatter Tests

        [Test]
        public void EnumerationComesBackTest()
        {
            Assert.That(RoundTrip(PaintEnum.Plain), Is.SameAs(PaintEnum.Plain));
            Assert.That(RoundTrip(PaintEnum.Glossy), Is.SameAs(PaintEnum.Glossy));
        }

        [Test]
        public void TypeThatInheritsThroughAnotherClassComesBackTest()
        {
            var glossy = (PaintEnumGlossy)PaintEnum.Glossy;

            Assert.That(RoundTrip(glossy), Is.SameAs(glossy));
            Assert.That(RoundTrip<PaintEnumGlossy?>(null), Is.Null);
        }

        [Test]
        public void ValueOfAnotherTypeIsRefusedTest()
        {
            var bytes = MessagePackSerializer.Serialize(PaintEnum.Plain, OPTIONS);

            Assert.That(() => MessagePackSerializer.Deserialize<PaintEnumGlossy>(bytes, OPTIONS), Throws.TypeOf<MessagePackSerializationException>());
        }

        [Test]
        public void BaseOfTheEnumerationComesBackTest()
        {
            StringEnum<PaintEnum> paint = PaintEnum.Plain;

            Assert.That(RoundTrip(paint), Is.SameAs(PaintEnum.Plain));
        }

        [Test]
        public void OtherTypesAreLeftToOthersTest()
        {
            Assert.That(StringEnumResolver.Instance.GetFormatter<string>(), Is.Null);
        }

        #endregion

        #region Tools

        private static T RoundTrip<T>(T value)
        {
            return MessagePackSerializer.Deserialize<T>(MessagePackSerializer.Serialize(value, OPTIONS), OPTIONS);
        }

        #endregion
    }
}
