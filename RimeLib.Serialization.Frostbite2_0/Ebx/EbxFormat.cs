namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>
/// The layouts of EBX files with their own type descriptors, named after the first engine with each. They share the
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

    /// <summary>
    /// Like the one before, with a magic of its own and a table of boxed values: values that have their type with them.
    /// Array types are named after what they hold, and the flags of types and fields have their kind one bit further up.
    /// </summary>
    Frostbite2016_4,

    /// <summary>Like the one before, with one bit less in the flags of types and fields for what they are flags of, and other names for array types.</summary>
    Frostbite2018_2,
}
