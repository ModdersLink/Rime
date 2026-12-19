using System;
using RimeLib.Content.Frostbite;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2_0.Frostbite.Sb
{
    public class SuperbundleEntry
    {
        public string Name { get; set; }

        public string Path { get; set; }

        public string? PatchPath { get; set; }

        public PackageManifest? ContainedPackage { get; set; }

        public TableOfContents<SuperbundleLayout> Toc { get; set; }

        public TableOfContents<SuperbundleLayout>? PatchToc { get; set; }

        /// <summary>
        /// The byte order of the payloads (EBX, resources, chunks) this superbundle holds. It is the
        /// platform's, not the bundle manifest's: a non-CAS superbundle keeps big-endian bundle headers on
        /// every platform, but a Win32 one still holds little-endian payloads. Deciding this from the CAS
        /// flag alone handed every resource of a Rime-built (non-CAS) Win32 superbundle a big-endian reader,
        /// so a MeshSet's first LOD pointer 0x70 read as 0x7000000000000000.
        /// </summary>
        public Endianness PayloadEndianness =>
            (Toc.Layout.Cas == true || Name.StartsWith("win32", StringComparison.OrdinalIgnoreCase))
                ? Endianness.LittleEndian
                : Endianness.BigEndian;

        public SuperbundleEntry(string p_Name, string p_Path, TableOfContents<SuperbundleLayout> p_Toc)
        {
            Name = p_Name;
            Path = p_Path;
            Toc = p_Toc;
        }
    }
}
