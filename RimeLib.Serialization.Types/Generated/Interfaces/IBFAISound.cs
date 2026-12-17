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

/// <summary>BFAISound, in Havana.</summary>
public interface IBFAISound : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	byte MaxInvestigators { get; set; }
	/// <summary>In Havana.</summary>
	byte Priority { get; set; }
	/// <summary>In Havana.</summary>
	float Radius { get; set; }
	/// <summary>In Havana.</summary>
	BFAISoundType SoundType { get; set; }
	/// <summary>In Havana.</summary>
	byte Volume { get; set; }
}
