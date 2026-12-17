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

/// <summary>MixerPresetGroupData, in Havana, Venice, Warsaw.</summary>
public interface IMixerPresetGroupData : IEbxSerializable
{
	float AttackTime { get; set; }
	CtrRef<IMixGroup> Group { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsAdditive { get; set; }
	bool IsDominant { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Priority { get; set; }
	List<IMixGroupPropertyValue> Properties { get; set; }
	float ReleaseTime { get; set; }
	MixGroupState State { get; set; }
}
