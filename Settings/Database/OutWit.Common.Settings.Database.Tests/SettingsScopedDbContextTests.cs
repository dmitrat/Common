using System.Linq;
using Microsoft.EntityFrameworkCore;
using OutWit.Common.Settings.Configuration;

namespace OutWit.Common.Settings.Database.Tests
{
    /// <summary>
    /// The context is public, so whoever makes one himself gets the tables of the scope asked for.
    /// </summary>
    [TestFixture]
    public class SettingsScopedDbContextTests
    {
        #region Model Tests

        [Test]
        public void EveryScopeHasItsOwnTablesWhoeverMakesTheContextTest()
        {
            Assert.Multiple(() =>
            {
                Assert.That(Tables(SettingsScope.Default, null), Is.EqualTo(new[] { "Settings", "SettingsGroups" }));
                Assert.That(Tables(SettingsScope.Global, null), Is.EqualTo(new[] { "SettingsGroups_Global", "Settings_Global" }));
                Assert.That(Tables(SettingsScope.User, "alice"), Is.EqualTo(new[] { "SettingsGroups_User", "Settings_User" }));
            });
        }

        [Test]
        public void ModelOfAScopeIsMadeOnceTest()
        {
            using var first = Create(SettingsScope.Global, null);
            using var second = Create(SettingsScope.Global, null);

            Assert.That(second.Model, Is.SameAs(first.Model));
        }

        #endregion

        #region Tools

        private static string[] Tables(SettingsScope scope, string? userId)
        {
            using var context = Create(scope, userId);

            return context.Model.GetEntityTypes()
                .Select(entity => entity.GetTableName()!)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
        }

        private static SettingsScopedDbContext Create(SettingsScope scope, string? userId)
        {
            // Nothing but what the documentation of the context asks for.
            var options = new DbContextOptionsBuilder<SettingsScopedDbContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;

            return new SettingsScopedDbContext(options, scope, userId);
        }

        #endregion
    }
}
