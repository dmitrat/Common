using System;

namespace OutWit.Common.Settings.Interfaces
{
    /// <summary>
    /// Optional interface for providers whose storage several programs share. What is read and then written back
    /// (<see cref="Configuration.SettingsMerger.Merge"/>, <see cref="Configuration.SettingsManager.Save"/>) is done
    /// between <see cref="Lock"/> and the end of what it returns, so nobody else's change falls in between.
    /// </summary>
    public interface ISettingsLockingProvider
    {
        /// <summary>
        /// Keeps every other writer of the storage out, in this program and in others. May be entered again by the
        /// thread that holds it.
        /// </summary>
        /// <returns>Lets the others in when it is disposed, on the same thread.</returns>
        IDisposable Lock();
    }
}
