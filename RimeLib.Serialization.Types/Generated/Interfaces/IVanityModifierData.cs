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

/// <summary>VanityModifierData, in Havana.</summary>
public interface IVanityModifierData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float ReputationModifier { get; set; }
	/// <summary>In Havana.</summary>
	float StatEventModifier { get; set; }
	/// <summary>In Havana.</summary>
	List<int> StatEvents { get; set; }
}
