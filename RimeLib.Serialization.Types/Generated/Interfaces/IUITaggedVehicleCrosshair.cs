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

/// <summary>UITaggedVehicleCrosshair, in Venice.</summary>
public interface IUITaggedVehicleCrosshair : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float MaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	int MaxSize { get; set; }
	/// <summary>In Venice.</summary>
	float MinDistance { get; set; }
	/// <summary>In Venice.</summary>
	int MinSize { get; set; }
}
