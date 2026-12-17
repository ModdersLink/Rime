///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>VanityUnlockAsset, in Havana.</summary>
public interface IVanityUnlockAsset : IVisualUnlockAsset
{
	/// <summary>In Havana.</summary>
	IVanityModifierData ModifierData { get; set; }
}
