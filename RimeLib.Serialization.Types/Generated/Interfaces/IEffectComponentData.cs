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

/// <summary>EffectComponentData, in Havana, Venice, Warsaw.</summary>
public interface IEffectComponentData : IComponentData
{
	bool AutoStart { get; set; }
	CtrRef<IEffectBlueprint> Effect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IEffectParameter> EffectParameters { get; set; }
	float EmitterParameter1 { get; set; }
	float EmitterParameter2 { get; set; }
	float EmitterParameter3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MaxInstances { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OverrideHeight { get; set; }
	bool SnapToWaterSurface { get; set; }
}
