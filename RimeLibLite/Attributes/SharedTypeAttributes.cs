using System;

namespace RimeLib.Serialization.Attributes
{
    /// <summary>
    /// The games that have a shared type or property. A property without it is in every game that has its type.
    /// </summary>
    [AttributeUsage(AttributeTargets.Interface | AttributeTargets.Enum | AttributeTargets.Property)]
    public class GamesAttribute : Attribute
    {
        public string[] Games { get; }

        public GamesAttribute(params string[] p_Games)
        {
            Games = p_Games;
        }
    }

    /// <summary>
    /// Hash the game's data files name a type or field by
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Property)]
    public class NameHashAttribute : Attribute
    {
        public uint Hash { get; }

        public NameHashAttribute(uint p_Hash)
        {
            Hash = p_Hash;
        }
    }
}
