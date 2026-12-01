using System;
using System.IO;
using NUnit.Framework;

namespace Unity.Shared.Core.Tests
{
    [NonParallelizable]
    public class SessionSwitchesTests
    {
        TempFolder dir;
        string savedRootEnv;
        string savedMutedEnv;

        [SetUp]
        public void SetUp()
        {
            dir = new TempFolder();
            savedRootEnv = Environment.GetEnvironmentVariable(Profiles.RootEnvironmentVariable);
            Environment.SetEnvironmentVariable(Profiles.RootEnvironmentVariable, null);
            savedMutedEnv = Environment.GetEnvironmentVariable(SessionSwitches.MutedEnvironmentVariable);
            Environment.SetEnvironmentVariable(SessionSwitches.MutedEnvironmentVariable, null);
            SessionSwitches.Muted = false;
            Profiles.Reset();
        }

        [TearDown]
        public void TearDown()
        {
            Environment.SetEnvironmentVariable(Profiles.RootEnvironmentVariable, savedRootEnv);
            Environment.SetEnvironmentVariable(SessionSwitches.MutedEnvironmentVariable, savedMutedEnv);
            SessionSwitches.Muted = false;
            Profiles.Reset();
            dir.Dispose();
        }

        [Test]
        public void SessionMuteReportsMutedWithoutTouchingSettingsJson()
        {
            Profiles.UseDataPath(dir.Path);
            var common = Profiles.Current.Settings.Common;
            common.MusicVolume = 0.4f;
            Profiles.Current.SaveSettings();
            string path = Path.Combine(dir.Path, "Profiles", "Default", "settings.json");
            string before = File.ReadAllText(path);

            SessionSwitches.Muted = true;
            Assert.That(common.MuteMusic, Is.True);
            Assert.That(common.MuteSfx, Is.True);
            Assert.That(common.MusicVolume, Is.EqualTo(0f));
            Assert.That(common.SfxVolume, Is.EqualTo(0f));

            Profiles.Current.SaveSettings();
            Assert.That(File.ReadAllText(path), Is.EqualTo(before), "the session mute never reaches settings.json");

            SessionSwitches.Muted = false;
            Assert.That(common.MuteMusic, Is.False);
            Assert.That(common.MusicVolume, Is.EqualTo(0.4f));
        }

        [TestCase("1", true)]
        [TestCase("true", true)]
        [TestCase(" YES ", true)]
        [TestCase("0", false)]
        [TestCase("", false)]
        public void MutedEnvironmentVariableIsReadAndApplied(string value, bool muted)
        {
            Environment.SetEnvironmentVariable(SessionSwitches.MutedEnvironmentVariable, value);
            Assert.That(SessionSwitches.MuteRequested(), Is.EqualTo(muted));
            Assert.That(SessionSwitches.ApplyMuteRequest(), Is.EqualTo(muted));
            Assert.That(SessionSwitches.Muted, Is.EqualTo(muted));
        }

        [TestCase("-muted")]
        [TestCase("-MUTED")]
        public void TheMutedSwitchIsReadInAnyCase(string arg)
        {
            Assert.That(SessionSwitches.MuteRequested(new[] { "Game.exe", arg }, null), Is.True);
            Assert.That(SessionSwitches.MuteRequested(new[] { "Game.exe", "--headless" }, null), Is.False);
            Assert.That(SessionSwitches.MuteRequested(null, null), Is.False);
        }

        [Test]
        public void TheObsoleteProfilesForwardersReadAndWriteTheNewOwner()
        {
#pragma warning disable CS0618
            Assert.That(Profiles.MutedEnvironmentVariable, Is.EqualTo(SessionSwitches.MutedEnvironmentVariable));
            Assert.That(Profiles.MutedCommandLineSwitch, Is.EqualTo(SessionSwitches.MutedCommandLineSwitch));
            Profiles.SessionMuted = true;
            Assert.That(SessionSwitches.Muted, Is.True);
            SessionSwitches.Muted = false;
            Assert.That(Profiles.SessionMuted, Is.False);
            Environment.SetEnvironmentVariable(SessionSwitches.MutedEnvironmentVariable, "1");
            Assert.That(Profiles.MutedOverride(), Is.True);
            Assert.That(Profiles.ApplyMutedOverride(), Is.True);
            Assert.That(SessionSwitches.Muted, Is.True);
#pragma warning restore CS0618
        }
    }
}
