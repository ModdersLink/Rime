using System.Collections.Generic;
using RimeLib.Frostbite;

namespace RimeLib.Havok
{
    /// <summary>An engine's destruction resources, its breakable bodies' physics, built in another engine's Havok.</summary>
    public interface IHavokDestructionConverter : IEngineInterface
    {
        /// <summary>Whether <see cref="Convert"/> builds resources for this target engine.</summary>
        bool SupportsTarget(EngineType p_Target);

        /// <summary>
        /// The resource with its packfiles built in <paramref name="p_Target"/>'s Havok, its Frostbite
        /// header kept, and what the target's classes have no room for, by what it is and how often.
        /// </summary>
        /// <param name="p_PartList">Whether the shape is a list with each part at its index, as a debris cluster's is.</param>
        /// <exception cref="System.NotSupportedException">The resource has something the conversion cannot carry, or the target is not supported.</exception>
        byte[] Convert(byte[] p_Resource, EngineType p_Target, out IReadOnlyDictionary<string, int> p_Dropped, bool p_PartList = false);
    }
}
