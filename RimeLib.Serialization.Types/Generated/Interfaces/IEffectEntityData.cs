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

/// <summary>EffectEntityData, in Havana, Venice, Warsaw.</summary>
public interface IEffectEntityData : ISpatialEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AttachToSpawnSurface { get; set; }
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableBool Enable { get; set; }
	/// <summary>In Venice.</summary>
	bool HighEndPc { get; set; }
	/// <summary>In Venice.</summary>
	bool LowEndPc { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableInt MaxActiveInstanceCount { get; set; }
	/// <summary>In Venice.</summary>
	uint MaxInstanceCount { get; set; }
	/// <summary>In Havana.</summary>
	int MaxInstanceCountTooCrowdedRadius { get; set; }
	/// <summary>In Venice.</summary>
	bool MediumPc { get; set; }
	bool ResetInstanceWhenStarted { get; set; }
	float StartDelay { get; set; }
	/// <summary>In Havana.</summary>
	float TooCrowdedRadius { get; set; }
}
