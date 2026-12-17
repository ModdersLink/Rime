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

/// <summary>EvasionTokenSettings, in Havana.</summary>
public interface IEvasionTokenSettings : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	int TokenCount { get; set; }
	/// <summary>In Havana.</summary>
	float TokenReuseTime { get; set; }
	/// <summary>In Havana.</summary>
	float UserRetryTime { get; set; }
	/// <summary>In Havana.</summary>
	float UserReuseTime { get; set; }
}
