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

/// <summary>FlapComponentData, in Havana, Venice, Warsaw.</summary>
public interface IFlapComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	bool AnimatePhysics { get; set; }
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
	RotationAxisEnum RotationAxis { get; set; }
	float RotationScale { get; set; }
}
