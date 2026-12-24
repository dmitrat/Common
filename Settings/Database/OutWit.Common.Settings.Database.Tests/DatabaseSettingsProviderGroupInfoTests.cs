using System;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OutWit.Common.Settings.Database.Tests.Utils;
using OutWit.Common.Settings.Providers;

namespace OutWit.Common.Settings.Database.Tests
{
    /// <summary>
    /// The names and the order of the groups: what is lost, what is heard, and what is let pass.
    /// </summary>
    [TestFixture]
    public class DatabaseSettingsProviderGroupInfoTests
    {
        #region Fields

        private string m_testDir = null!;

        #endregion

        #region Setup

        [SetUp]
        public void Setup()
        {
            m_testDir = Path.Combine(Path.GetTempPath(), "OutWit.Settings.GroupInfo.Tests", Guid.NewGuid().ToString());
            Directory.CreateDirectory(m_testDir);
        }

        [TearDown]
        public void TearDown()
        {
            // Pooled connections keep the file open after the context is disposed.
            SqliteConnection.ClearAllPools();

            if (Directory.Exists(m_testDir))
                Directory.Delete(m_testDir, recursive: true);
        }

        #endregion

        #region Write Tests

        [Test]
        public void GroupWithoutDisplayNameCostsNoOtherTest()
        {
            var provider = CreateProvider();

            provider.WriteGroupInfo(new[]
            {
                new SettingsGroupInfo { Group = "General", DisplayName = "Main", Priority = 1 },
                new SettingsGroupInfo { Group = "Advanced", DisplayName = null!, Priority = 2 }
            });

            var groups = provider.ReadGroupInfo().OrderBy(group => group.Priority).ToList();
            Assert.That(groups.Select(group => group.Group), Is.EqualTo(new[] { "General", "Advanced" }));
            Assert.That(groups.Select(group => group.DisplayName), Is.EqualTo(new[] { "Main", "" }));
        }

        [Test]
        public void GroupInfoThatCannotBeWrittenIsHeardAndKeepsWhatWasThereTest()
        {
            var provider = CreateProvider();
            provider.WriteGroupInfo(new[] { new SettingsGroupInfo { Group = "General", DisplayName = "Main", Priority = 1 } });

            Assert.That(() => provider.WriteGroupInfo(new[]
            {
                new SettingsGroupInfo { Group = "Advanced", Priority = 1 },
                new SettingsGroupInfo { Group = "Advanced", Priority = 2 }
            }), Throws.InstanceOf<DbUpdateException>());

            Assert.That(provider.ReadGroupInfo().Single().Group, Is.EqualTo("General"));
        }

        [Test]
        public void TableThatIsNotThereIsLetPassTest()
        {
            var options = new DbContextOptionsBuilder<TestAppDbContext>()
                .UseSqlite($"Data Source={Path.Combine(m_testDir, "empty.db")}")
                .Options;
            var provider = new DatabaseSettingsProvider(() => new TestAppDbContext(options));

            Assert.That(() => provider.WriteGroupInfo(new[] { new SettingsGroupInfo { Group = "General" } }), Throws.Nothing);
            Assert.That(provider.ReadGroupInfo(), Is.Empty);
        }

        #endregion

        #region Tools

        private DatabaseSettingsProvider CreateProvider()
        {
            return new DatabaseSettingsProvider(options => options.UseSqlite($"Data Source={Path.Combine(m_testDir, "settings.db")}"));
        }

        #endregion
    }
}
