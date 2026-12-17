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

/// <summary>VehicleEffectSet, in Warsaw.</summary>
public interface IVehicleEffectSet : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IRibbonVolumeTemplateData> ContactTrail { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IEffectBlueprint> WheelEffect { get; set; }
}
