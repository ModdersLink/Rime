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

/// <summary>SoundPatchConfigurationParameterEntry, in Venice.</summary>
public interface ISoundPatchConfigurationParameterEntry : ISoundPatchConfigurationEntry
{
	/// <summary>In Venice.</summary>
	uint NameHash { get; set; }
	/// <summary>In Venice.</summary>
	float Value { get; set; }
}
