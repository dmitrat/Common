using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace OutWit.Common.Settings.Files
{
    /// <summary>
    /// The lock of a settings file that several programs share: a file beside it, <c>settings.json.lock</c>, which one
    /// program at a time holds open. The file stays; only holding it means something.
    /// </summary>
    public sealed class SettingsFileLock
    {
        #region Constants

        /// <summary>What the lock's file is called: the settings file's name and this.</summary>
        public const string EXTENSION = ".lock";

        // A program holds it for milliseconds. One that hangs with it must not keep all the others from starting.
        private static readonly TimeSpan PATIENCE = TimeSpan.FromSeconds(10);

        private static readonly TimeSpan PAUSE = TimeSpan.FromMilliseconds(5);

        // "Another program has it open": Windows by its two codes, Linux and macOS by the number of EWOULDBLOCK.
        private const int SHARING_VIOLATION = unchecked((int)0x80070020);

        private const int LOCK_VIOLATION = unchecked((int)0x80070021);

        private const int WOULD_BLOCK_LINUX = 11;

        private const int WOULD_BLOCK_MAC = 35;

        #endregion

        #region Fields

        private readonly object m_gate;

        private readonly string? m_path;

        private FileStream? m_file;

        private int m_depth;

        #endregion

        #region Constructors

        /// <summary>
        /// Makes the lock of a settings file. Nothing is written before it is entered.
        /// </summary>
        /// <param name="filePath">The settings file; empty for settings that are in no file, which only the threads of
        /// this program share.</param>
        /// <param name="gate">What the threads of this program wait on.</param>
        public SettingsFileLock(string filePath, object gate)
        {
            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            m_path = filePath.Length == 0 ? null : filePath + EXTENSION;
            m_gate = gate ?? throw new ArgumentNullException(nameof(gate));
        }

        #endregion

        #region Functions

        /// <summary>
        /// Waits for its turn and holds the file; the thread that holds it may enter again. Where no lock can be had (a
        /// folder this program may not write to, a holder that hangs) it goes on without one.
        /// </summary>
        /// <returns>Ends the holding when it is disposed, on the same thread.</returns>
        public IDisposable Enter()
        {
            Monitor.Enter(m_gate);
            try
            {
                if (m_depth == 0)
                    m_file = Take();

                m_depth++;
                return new Holding(this);
            }
            catch
            {
                Monitor.Exit(m_gate);
                throw;
            }
        }

        /// <summary>
        /// Reads the file, and a second time in its turn when there was none: another program may just have been putting a
        /// new one in its place, and "nothing was ever set" would bring the defaults back over what the user chose.
        /// </summary>
        /// <param name="read">Reads it; null when there is none.</param>
        /// <returns>Its text; null when there is none.</returns>
        public string? Read(Func<string?> read)
        {
            if (read == null)
                throw new ArgumentNullException(nameof(read));

            // No lock beside it: no program that takes part has ever written it.
            var text = read();
            if (text != null || m_path == null || !File.Exists(m_path))
                return text;

            using (Enter())
                return read();
        }

        #endregion

        #region Tools

        private FileStream? Take()
        {
            if (m_path == null)
                return null;

            var waited = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    var directory = Path.GetDirectoryName(m_path);
                    if (!string.IsNullOrEmpty(directory))
                        Directory.CreateDirectory(directory);

                    return new FileStream(m_path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1);
                }
                catch (IOException exception) when (IsHeld(exception) && waited.Elapsed < PATIENCE)
                {
                    Thread.Sleep(PAUSE);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    return null;
                }
            }
        }

        private static bool IsHeld(IOException exception)
        {
            return exception.HResult is SHARING_VIOLATION or LOCK_VIOLATION or WOULD_BLOCK_LINUX or WOULD_BLOCK_MAC;
        }

        private void Leave()
        {
            if (--m_depth == 0)
            {
                m_file?.Dispose();
                m_file = null;
            }

            Monitor.Exit(m_gate);
        }

        #endregion

        #region Nested Types

        private sealed class Holding : IDisposable
        {
            private SettingsFileLock? m_lock;

            public Holding(SettingsFileLock owner)
            {
                m_lock = owner;
            }

            public void Dispose()
            {
                Interlocked.Exchange(ref m_lock, null)?.Leave();
            }
        }

        #endregion
    }
}
