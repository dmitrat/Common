using OutWit.Common.Licensing.Crypto;

namespace OutWit.Common.Licensing.Tests.Crypto
{
    /// <summary>
    /// One licence, one spelling: what the framework's decoder would forgive is refused here.
    /// </summary>
    [TestFixture]
    public sealed class Base64UrlTests
    {
        #region Decode Tests

        [Test]
        public void EveryByteComesBackTest()
        {
            for (var length = 1; length <= 4; length++)
            {
                for (var value = 0; value <= byte.MaxValue; value++)
                {
                    var bytes = new byte[length];
                    Array.Fill(bytes, (byte)value);

                    Assert.That(Base64Url.Decode(Base64Url.Encode(bytes)), Is.EqualTo(bytes));
                }
            }
        }

        [TestCase("+/8", TestName = "The standard alphabet is refused")]
        [TestCase("YQ==", TestName = "Padding is refused")]
        [TestCase("YWJj \r\n ", TestName = "Blanks are refused")]
        [TestCase("YR", TestName = "Stray bits in the last character are refused")]
        [TestCase("a", TestName = "A length no bytes have is refused")]
        [TestCase("!!!", TestName = "What is in no alphabet is refused")]
        [TestCase("", TestName = "Nothing is refused")]
        public void AnotherSpellingIsRefusedTest(string value)
        {
            Assert.That(Base64Url.Decode(value), Is.Null);
        }

        #endregion
    }
}
