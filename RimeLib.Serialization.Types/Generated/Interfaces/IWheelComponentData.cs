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

/// <summary>WheelComponentData, in Havana, Venice, Warsaw.</summary>
public interface IWheelComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	bool AnimatePhysics { get; set; }
	CtrRef<IWheelConfigData> Config { get; set; }
	float EffectClampVelocity { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IHealthStateData> HealthStates { get; set; }
	/// <summary>In Venice.</summary>
	bool IsFragile { get; set; }
	/// <summary>In Venice.</summary>
	bool IsNetworkable { get; set; }
	/// <summary>In Venice.</summary>
	bool IsSupported { get; set; }
	/// <summary>In Venice.</summary>
	bool IsWindow { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IPartLinkData> PartLinks { get; set; }
	WheelPhysicsType PhysicsType { get; set; }
}
