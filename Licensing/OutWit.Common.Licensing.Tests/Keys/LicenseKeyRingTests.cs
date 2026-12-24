using OutWit.Common.Licensing.Keys;

namespace OutWit.Common.Licensing.Tests.Keys
{
    /// <summary>
    /// A ring is read at the start of a product, so whatever the resource holds, reading it never throws.
    /// </summary>
    [TestFixture]
    public sealed class LicenseKeyRingTests
    {
        #region FromJson Tests

        [Test]
        public void ANullKeyAloneIsAnEmptyRingTest()
        {
            var ring = LicenseKeyRing.FromJson("""{ "product": "TestProduct", "keys": [ null ] }""");

            Assert.That(ring.Keys, Is.Empty);
        }

        [Test]
        public void ANullKeyDoesNotHideTheOthersTest()
        {
            var ring = LicenseKeyRing.FromJson("""{ "product": "TestProduct", "keys": [ null, { "kid": "key-1" } ] }""");

            Assert.That(ring.Keys, Has.Count.EqualTo(1));
            Assert.That(ring.Find("key-1"), Is.Not.Null);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("null")]
        [TestCase("not json")]
        [TestCase("[]")]
        [TestCase("""{ "keys": null }""")]
        [TestCase("""{ "keys": 1 }""")]
        public void WhatIsNoRingIsAnEmptyRingTest(string? json)
        {
            Assert.That(LicenseKeyRing.FromJson(json).Keys, Is.Empty);
        }

        #endregion
    }
}
