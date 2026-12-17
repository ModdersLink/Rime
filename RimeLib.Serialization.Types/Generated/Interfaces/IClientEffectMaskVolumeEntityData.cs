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

/// <summary>ClientEffectMaskVolumeEntityData, in Venice, Warsaw.</summary>
public interface IClientEffectMaskVolumeEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 ApplyEffectCurve { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LifeTimeInSeconds { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Radius { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float UpdatePeriodInSeconds { get; set; }
}
