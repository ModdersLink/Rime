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

/// <summary>AudioNamePatchPair, in Havana.</summary>
public interface IAudioNamePatchPair : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	uint NameHash { get; set; }
	/// <summary>In Havana.</summary>
	VehicleSoundPatch patch { get; set; }
}
