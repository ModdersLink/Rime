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

/// <summary>CinematicInEntityData, in Havana.</summary>
public interface ICinematicInEntityData : ICinematicCommonEntityData
{
	/// <summary>In Havana.</summary>
	string InstanceName { get; set; }
	/// <summary>In Havana.</summary>
	bool InstantFadeIfCinematicNotLoaded { get; set; }
}
