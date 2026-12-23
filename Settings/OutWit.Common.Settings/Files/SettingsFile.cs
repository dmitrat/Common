using System;
using System.IO;
using System.Text;
using System.Threading;

namespace OutWit.Common.Settings.Files
{
    /// <summary>
    /// A text file other programs read and replace at the same time: read whole while it is being replaced, and put in
    /// place whole.
    /// </summary>
    public static class SettingsFile
    {
        #region Constants

        private const int MISSING_ATTEMPTS = 4;

        private const int BUSY_ATTEMPTS = 200;

        private static readonly TimeSpan PAUSE = TimeSpan.FromMilliseconds(5);

        #endregion

        #region Functions

        /// <summary>
        /// Reads the file.
        /// </summary>
        /// <param name="path">The file.</param>
        /// <returns>Its text; null when there is no such file.</returns>
        public static string? Read(string path)
        {
            if (path == null)
                throw new ArgumentNullException(nameof(path));

            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    using var reader = new StreamReader(stream);
                    return reader.ReadToEnd();
                }
                catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
                {
                    // Windows shows no file for a moment while another program puts a new one in its place. To take that
                    // for "nothing was ever set" would write the defaults over what the user chose.
                    if (attempt >= MISSING_ATTEMPTS || !File.Exists(path + SettingsFileLock.EXTENSION))
                        return null;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException && attempt < BUSY_ATTEMPTS)
                {
                    // Somebody has it to himself: it is read when he is done.
                }

                Thread.Sleep(PAUSE);
            }
        }

        /// <summary>
        /// Puts the file in place, whole or not at all; one that already holds this text is left alone.
        /// </summary>
        /// <param name="path">The file; its folder is made when it is missing.</param>
        /// <param name="text">What it is to hold.</param>
        public static void Write(string path, string text)
        {
            if (path == null)
                throw new ArgumentNullException(nameof(path));
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            if (Read(path) == text)
                return;

            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            // Written beside it, closed, and then renamed over it: whoever dies on the way leaves the old one as it was.
            var fresh = $"{path}.{Environment.ProcessId}.tmp";
            try
            {
                File.WriteAllText(fresh, text, new UTF8Encoding(false));
                Replace(fresh, path);
            }
            catch
            {
                try
                {
                    File.Delete(fresh);
                }
                catch
                {
                    // The first failure is the one worth telling.
                }

                throw;
            }
        }

        #endregion

        #region Tools

        private static void Replace(string fresh, string path)
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    File.Move(fresh, path, overwrite: true);
                    return;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException && attempt < BUSY_ATTEMPTS)
                {
                    // Windows lets no file take the name of one that somebody reads this moment.
                    Thread.Sleep(PAUSE);
                }
            }
        }

        #endregion
    }
}
