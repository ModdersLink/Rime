namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>
/// The two layouts of version 2 EBX files (magic 0x0FB2D1CE), named after the first engine with each. They share the
/// descriptors, imports, arrays and strings and differ in the header, the instance ranges and how instances lie.
/// </summary>
public enum EbxFormat
{
    /// <summary>Every instance has a GUID, the header names the primary one, and ranges are sorted by type name.</summary>
    Frostbite2_0,

    /// <summary>
    /// Only exported instances have a GUID, the others are known by their index; the first instance is the primary
    /// one. Counts are 16 bits, and types aligned to 4 start 8 bytes before their data.
    /// </summary>
    Frostbite2013_2,
}
