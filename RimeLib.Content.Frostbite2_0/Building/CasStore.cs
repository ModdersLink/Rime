using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Building
{
    /// <summary>
    /// A catalog NAME.cat with its files NAME_01.cas and on, that builds add to, so that what several levels need is there
    /// once. A build writes files of its own and never into one that is there, as a game may have it open. The catalog is
    /// replaced when they are complete, so one that stops halfway leaves it as it was. Only one build at a time has it open.
    /// As a catalog has room for only so many files, <see cref="Merge"/> makes few of many.
    /// </summary>
    public sealed class CasStore : IPayloadStore
    {
        // An offset has 32 bits, and a file number 8. A stock Venice Unleashed client can download files of this size.
        private const long c_MaxFileSize = 200L << 20;
        private const int c_MaxFiles = byte.MaxValue;
        private const int c_RetryMs = 200;

        /// <summary>How long a game gets to finish reading a catalog that is to be replaced.</summary>
        private const int c_ReplaceMs = 30_000;

        /// <summary>With more files than this they are merged before a build adds some, which can be a dozen.</summary>
        private const int c_ManyFiles = 200;

        /// <summary>The size of a merged file when none is given.</summary>
        public const long c_MergedSize = 1000L << 20;

        /// <summary>At the end of the name of a file that is not complete.</summary>
        private const string c_New = ".new";

        private readonly string m_Path;
        private readonly string m_Folder;
        private readonly string m_Name;
        private readonly long m_Limit;
        private readonly FileStream m_Lock;
        private readonly Catalog m_Catalog;
        private readonly List<string> m_Written = [];

        /// <summary>The numbers of the files that are there, and of those that the catalog names.</summary>
        private readonly SortedSet<int> m_Numbers = [];
        private int m_Number;
        private FileStream? m_File;
        private bool m_Changed;

        /// <summary>Waits until no other build has the catalog, and reads it, or begins a new one.</summary>
        /// <param name="p_Path">The path of the .cat file.</param>
        /// <exception cref="BuildException">It cannot be a catalog that is written to.</exception>
        public CasStore(string p_Path, long p_Limit = c_MaxFileSize)
        {
            if (!Path.GetExtension(p_Path).Equals(".cat", StringComparison.OrdinalIgnoreCase) || Path.GetFileNameWithoutExtension(p_Path).Length == 0)
                throw new BuildException(BuildError.InvalidInput, $"The catalog has to be the path of a .cat file, not '{p_Path}'.", Field: "catalog");

            m_Path = Path.GetFullPath(p_Path);
            m_Folder = Path.GetDirectoryName(m_Path)!;
            m_Name = Path.GetFileNameWithoutExtension(m_Path);
            m_Limit = p_Limit;
            m_Lock = Lock();
            try
            {
                m_Catalog = Read();
                foreach (var (s_Left, _) in Files(c_New))
                    File.Delete(s_Left);
                // Left by a build that was stopped, or by a merge while a game had it open. Without a catalog it is not known whose they are.
                foreach (var (s_Left, s_Number) in Files("").Where(p_F => !m_Numbers.Contains(p_F.Number)))
                {
                    if (!File.Exists(m_Path) || !TryDelete(s_Left))
                        m_Numbers.Add(s_Number);
                }

                if (m_Numbers.Count > c_ManyFiles)
                {
                    try
                    {
                        Merge(c_MergedSize);
                    }
                    catch (BuildException)
                    {
                        // The build may still do with the numbers and the space that are left.
                    }
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public IReadOnlyCollection<Sha1> Hashes => (IReadOnlyCollection<Sha1>)m_Catalog.Entries.Keys;

        private FileStream Lock()
        {
            try
            {
                Directory.CreateDirectory(m_Folder);
            }
            catch (Exception s_Ex) when (s_Ex is IOException or UnauthorizedAccessException)
            {
                throw Refused(s_Ex);
            }

            while (true)
            {
                try
                {
                    // The file stays: with one that is deleted, two builds could each have a lock of their own.
                    return new FileStream(m_Path + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                }
                catch (IOException s_Ex) when (IsInUse(s_Ex))
                {
                    Thread.Sleep(c_RetryMs);
                }
                catch (Exception s_Ex) when (s_Ex is IOException or UnauthorizedAccessException)
                {
                    throw Refused(s_Ex);
                }
            }
        }

        /// <summary>Whether another process has the file: ERROR_SHARING_VIOLATION, or EWOULDBLOCK on Linux and on macOS.</summary>
        private static bool IsInUse(IOException p_Exception) => p_Exception.GetType() == typeof(IOException) && p_Exception.HResult is unchecked((int)0x80070020) or 11 or 35;

        private BuildException Refused(Exception p_Exception) =>
            new(BuildError.Refused, $"The catalog '{m_Path}' cannot be written: {p_Exception.Message}", Field: "catalog");

        private Catalog Read()
        {
            if (!File.Exists(m_Path))
                return new Catalog { Path = m_Path };

            Catalog s_Catalog;
            try
            {
                s_Catalog = new Catalog(m_Path);
            }
            catch (Exception s_Ex)
            {
                throw new BuildException(BuildError.InvalidInput, $"The catalog '{m_Path}' cannot be read, so nothing is added to it: {s_Ex.Message}", Field: "catalog");
            }

            m_Numbers.UnionWith(s_Catalog.Entries.Values.Select(p_E => (int)p_E.FileNumber));
            // What is lost can be added again, and so is what the game cannot read, as older builds put it at the start of a file.
            foreach (var s_File in s_Catalog.Entries.Values.GroupBy(p_E => p_E.FileNumber))
            {
                var s_Info = new FileInfo(CasPath((int)s_File.Key));
                var s_Length = s_Info.Exists ? s_Info.Length : 0;
                foreach (var s_Entry in s_File.Where(p_E => p_E.FileOffset == 0 || (long)p_E.FileOffset + p_E.FileSize > s_Length))
                    m_Changed |= s_Catalog.Entries.TryRemove(s_Entry.Hash, out _);
            }

            return s_Catalog;
        }

        private string CasPath(int p_Number) => Path.Join(m_Folder, Catalog.CasName(m_Path, (uint)p_Number));

        /// <summary>The .cas files of this catalog that are there, with this at the end of their names.</summary>
        private List<(string Path, int Number)> Files(string p_Ending)
        {
            var s_Files = new List<(string, int)>();
            foreach (var s_File in Directory.EnumerateFiles(m_Folder, m_Name + "_*.cas" + p_Ending))
            {
                // Another catalog's name can begin like this one's.
                var s_Digits = Path.GetFileName(s_File.AsSpan())[(m_Name.Length + 1)..^(".cas".Length + p_Ending.Length)];
                if (int.TryParse(s_Digits, NumberStyles.None, CultureInfo.InvariantCulture, out var s_Number) && Path.GetFileName(CasPath(s_Number)) + p_Ending == Path.GetFileName(s_File))
                    s_Files.Add((s_File, s_Number));
            }

            return s_Files;
        }

        /// <summary>False when a game has it open.</summary>
        private static bool TryDelete(string p_File)
        {
            try
            {
                SharedFileStream.Release(p_File);
                File.Delete(p_File);
                return !File.Exists(p_File);
            }
            catch (Exception s_Ex) when (s_Ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }

        public void Add(Sha1 p_Hash, byte[] p_Data)
        {
            if (m_Catalog.ContainsEntry(p_Hash))
                return;

            if (m_File == null || m_File.Position > 0 && m_File.Position + CasCatalogWriter.c_HeaderSize + p_Data.Length > m_Limit)
            {
                Complete();
                Begin();
            }

            Write(p_Hash, p_Data);
        }

        /// <summary>Begins a file. The number of one that is gone is used again as late as possible, as a game may still have the catalog that names it.</summary>
        private void Begin()
        {
            m_Number = m_Numbers.Count == 0 ? 1 : m_Numbers.Max + 1;
            if (m_Number > c_MaxFiles)
                m_Number = Enumerable.Range(1, c_MaxFiles).FirstOrDefault(p_N => !m_Numbers.Contains(p_N));
            if (m_Number == 0)
                throw new BuildException(BuildError.TooLarge, $"The catalog '{m_Path}' has no room left: it has {c_MaxFiles} files, which is the most.", Field: "catalog");
            m_File = new FileStream(CasPath(m_Number) + c_New, FileMode.Create, FileAccess.Write, FileShare.Read);
            m_Written.Add(m_File.Name);
            m_Numbers.Add(m_Number);
        }

        private void Write(Sha1 p_Hash, byte[] p_Data)
        {
            m_Catalog.Entries[p_Hash] = new CatalogEntry(m_Catalog) { Hash = p_Hash, FileNumber = (uint)m_Number, FileOffset = CasCatalogWriter.WritePayload(m_File!, p_Hash, p_Data), FileSize = (uint)p_Data.Length };
            m_Changed = true;
        }

        /// <summary>
        /// Copies the files of up to half this size together into files of up to this size, and deletes them. The catalog is
        /// replaced after each new file, so that this can stop anywhere and needs the room of only one more file.
        /// </summary>
        /// <returns>How many files it took the place of, and with how many.</returns>
        public (int Old, int New) Merge(long p_Size)
        {
            var (s_Old, s_New) = (0, 0);
            while (true)
            {
                var s_Total = 0L;
                var s_Group = m_Catalog.Entries.Values.GroupBy(p_E => (int)p_E.FileNumber)
                    .Select(p_F => (Number: p_F.Key, Size: p_F.Sum(p_E => CasCatalogWriter.c_HeaderSize + (long)p_E.FileSize), Entries: p_F.OrderBy(p_E => p_E.FileOffset).ToList()))
                    .Where(p_F => p_F.Size <= p_Size / 2)
                    .OrderBy(p_F => p_F.Size).ThenBy(p_F => p_F.Number)
                    .TakeWhile(p_F => (s_Total += p_F.Size) <= p_Size)
                    .ToList();
                if (s_Group.Count < 2)
                    return (s_Old, s_New);

                var s_Needed = s_Group.Sum(p_F => p_F.Size);
                if (FreeSpace() is { } s_Free && s_Free < s_Needed)
                    throw new BuildException(BuildError.Refused, $"There is not enough free space to merge the catalog '{m_Path}': the next file needs {(s_Needed >> 20) + 1} MB, and {s_Free >> 20} MB are free.", Field: "catalog");

                Begin();
                foreach (var s_File in s_Group)
                {
                    using var s_From = new FileStream(CasPath(s_File.Number), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    foreach (var s_Entry in s_File.Entries)
                    {
                        var s_Data = new byte[s_Entry.FileSize];
                        s_From.Position = s_Entry.FileOffset;
                        s_From.ReadExactly(s_Data);
                        Write(s_Entry.Hash, s_Data);
                    }
                }

                Save();
                // One that a game has open is left for a later build.
                foreach (var s_File in s_Group.Where(p_F => TryDelete(CasPath(p_F.Number))))
                    m_Numbers.Remove(s_File.Number);
                s_Old += s_Group.Count;
                s_New++;
            }
        }

        /// <summary>None where it is not known, such as on a network share.</summary>
        private long? FreeSpace()
        {
            try
            {
                return new DriveInfo(OperatingSystem.IsWindows() ? Path.GetPathRoot(m_Folder)! : m_Folder).AvailableFreeSpace;
            }
            catch (Exception s_Ex) when (s_Ex is ArgumentException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        private void Complete()
        {
            // The catalog must not reach the disk before what it refers to.
            m_File?.Flush(true);
            m_File?.Dispose();
            m_File = null;
        }

        public void Save()
        {
            if (!m_Changed)
                return;

            Complete();
            for (var i = 0; i < m_Written.Count; i++)
            {
                SharedFileStream.Release(m_Written[i][..^c_New.Length]);
                File.Move(m_Written[i], m_Written[i][..^c_New.Length]);
                m_Written[i] = m_Written[i][..^c_New.Length];
            }

            CasCatalogWriter.WriteCatalog(m_Path + c_New, m_Catalog.Entries.Values.OrderBy(p_E => p_E.FileNumber).ThenBy(p_E => p_E.FileOffset));
            Replace();
            m_Written.Clear();
            m_Changed = false;
        }

        /// <summary>Puts the new catalog in the place of the old one. On Windows that has to wait while a game reads the old one.</summary>
        private void Replace()
        {
            var s_Watch = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    File.Move(m_Path + c_New, m_Path, true);
                    return;
                }
                catch (Exception s_Ex) when (s_Ex is IOException or UnauthorizedAccessException)
                {
                    if (s_Watch.ElapsedMilliseconds > c_ReplaceMs)
                        throw Refused(s_Ex);
                    Thread.Sleep(c_RetryMs);
                }
            }
        }

        /// <summary>Lets the next build have the catalog. What was not saved is gone.</summary>
        public void Dispose()
        {
            m_File?.Dispose();
            m_File = null;
            foreach (var s_File in m_Written)
                File.Delete(s_File);
            m_Written.Clear();
            m_Lock.Dispose();
        }
    }
}
