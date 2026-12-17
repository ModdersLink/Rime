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

/// <summary>IrReverbEntityData, in Havana, Venice, Warsaw.</summary>
public interface IIrReverbEntityData : IEntityData
{
	FadeCurveType FadeCurve { get; set; }
	float Gain { get; set; }
	CtrRef<IImpulseResponseAsset> ImpulseResponse { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsDominant { get; set; }
	float Volume { get; set; }
}
