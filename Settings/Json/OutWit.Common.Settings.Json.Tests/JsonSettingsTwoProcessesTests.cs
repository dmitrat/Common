using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OutWit.Common.Settings.Configuration;
using OutWit.Common.Settings.Files;

namespace OutWit.Common.Settings.Json.Tests
{
    /// <summary>
    /// Several programs over one settings file, each with a provider and a manager of its own: a terminal that is started
    /// a dozen times at once, a window beside it.
    /// </summary>
    [TestFixture]
    public class JsonSettingsTwoProcessesTests
    {
        #region Constants

        private const int PROGRAMS = 12;

        private const int ROUNDS = 5;

        private const int GROUPS = 8;

        #endregion

        #region Fields

        private string m_testDir = null!;

        private string m_defaults = null!;

        private string m_user = null!;

        #endregion

        #region Setup

        [SetUp]
        public void Setup()
        {
            m_testDir = Path.Combine(Path.GetTempPath(), "OutWit.Settings.TwoProcessesTests", Guid.NewGuid().ToString());
            Directory.CreateDirectory(m_testDir);
            m_defaults = Path.Combine(m_testDir, "defaults.json");
            m_user = Path.Combine(m_testDir, "user.json");
            var groups = Enumerable.Range(0, GROUPS).Select(group =>
                $"\"Group{group}\": [ {{ \"key\": \"Model\", \"value\": \"default\", \"valueKind\": \"String\" }}, {{ \"key\": \"Key\", \"value\": \"\", \"valueKind\": \"String\" }} ]");
            File.WriteAllText(m_defaults, "{" + string.Join(",", groups) + "}");
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(m_testDir))
                Directory.Delete(m_testDir, recursive: true);
        }

        #endregion

        #region Tests

        [Test]
        public void ProgramsThatStartTogetherKeepWhatTheUserSetTest()
        {
            var first = Start();
            for (var group = 0; group < GROUPS; group++)
                first[$"Group{group}"]["Model"].Value = "chosen";
            first.Save();

            for (var round = 0; round < ROUNDS; round++)
            {
                var seen = Together(_ => Enumerable.Range(0, GROUPS).Select(group => (string)Start()[$"Group{group}"]["Model"].Value).ToList());

                Assert.That(seen.SelectMany(values => values).Distinct(), Is.EqualTo(new[] { "chosen" }), $"what each program works with, round {round}");
                Assert.That(Stored("Model").Distinct(), Is.EqualTo(new[] { "chosen" }), $"what the file holds, round {round}");
            }
        }

        [Test]
        public void ProgramsThatSaveTogetherLoseNothingOfEachOtherTest()
        {
            Start();

            Together(program =>
            {
                var manager = Start();
                manager[$"Group{program % GROUPS}"][program < GROUPS ? "Model" : "Key"].Value = $"set by {program}";
                manager.Save();
                return true;
            });

            Assert.That(Stored("Model"), Is.EqualTo(Enumerable.Range(0, GROUPS).Select(program => $"set by {program}")));
            Assert.That(Stored("Key").Take(PROGRAMS - GROUPS), Is.EqualTo(Enumerable.Range(GROUPS, PROGRAMS - GROUPS).Select(program => $"set by {program}")));
        }

        [Test]
        public void AStartThatChangesNothingWritesNothingTest()
        {
            Start();
            var written = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            File.SetLastWriteTimeUtc(m_user, written);

            Start();

            Assert.That(File.GetLastWriteTimeUtc(m_user), Is.EqualTo(written));
        }

        [Test]
        public void ALockSomebodyElseHoldsIsWaitedForTest()
        {
            Start();
            using var theirs = new FileStream(m_user + SettingsFileLock.EXTENSION, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            var ours = Task.Run(() =>
            {
                using var held = new JsonSettingsProvider(m_user).Lock();
            });

            Assert.That(ours.Wait(200), Is.False);
            theirs.Dispose();
            Assert.That(ours.Wait(5000), Is.True);
        }

        [Test]
        public void SettingsInNoFileLeaveNoLockBehindTest()
        {
            var gate = new object();
            using (new SettingsFileLock(string.Empty, gate).Enter())
                Assert.That(Monitor.IsEntered(gate), Is.True);

            Assert.That(Monitor.IsEntered(gate), Is.False);
            Assert.That(File.Exists(SettingsFileLock.EXTENSION), Is.False);
        }

        #endregion

        #region Tools

        private SettingsManager Start()
        {
            var manager = new SettingsBuilder()
                .UseJsonFile(m_defaults, SettingsScope.Default)
                .UseJsonFile(m_user, SettingsScope.User)
                .Build();
            manager.Merge();
            manager.Load();
            return manager;
        }

        private IReadOnlyList<string> Stored(string key)
        {
            var provider = new JsonSettingsProvider(m_user);
            return Enumerable.Range(0, GROUPS).Select(group => provider.Read($"Group{group}").Single(entry => entry.Key == key).Value).ToList();
        }

        private static IReadOnlyList<T> Together<T>(Func<int, T> program)
        {
            using var ready = new Barrier(PROGRAMS);
            var programs = Enumerable.Range(0, PROGRAMS).Select(number => Task.Factory.StartNew(() =>
            {
                ready.SignalAndWait();
                return program(number);
            }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)).ToArray();
            Task.WaitAll(programs);
            return programs.Select(one => one.Result).ToList();
        }

        #endregion
    }
}
