using OutWit.Common.Licensing.Crypto;
using OutWit.Common.Licensing.Keys;

namespace OutWit.Common.Licensing.Tests.Crypto
{
    [TestFixture]
    public sealed class LicenseSignerTests
    {
        #region Constants

        private const string SIGNING_INPUT = "header.payload";

        #endregion

        #region Verify Tests

        [Test]
        public void VerifyIsFalseWithoutASignatureTest()
        {
            var (publicKey, _) = LicenseSigner.GenerateKeyPair(LicenseAlgorithm.ES256);

            Assert.That(LicenseSigner.Verify(SIGNING_INPUT, null, publicKey, LicenseAlgorithm.ES256), Is.False);
            Assert.That(LicenseSigner.Verify(SIGNING_INPUT, Array.Empty<byte>(), publicKey, LicenseAlgorithm.ES256), Is.False);
        }

        [Test]
        public void VerifyIsTrueForItsOwnSignatureTest()
        {
            var (publicKey, privateKey) = LicenseSigner.GenerateKeyPair(LicenseAlgorithm.ES256);
            var signature = LicenseSigner.Sign(SIGNING_INPUT, privateKey, LicenseAlgorithm.ES256);

            Assert.That(LicenseSigner.Verify(SIGNING_INPUT, signature, publicKey, LicenseAlgorithm.ES256), Is.True);
        }

        #endregion
    }
}
