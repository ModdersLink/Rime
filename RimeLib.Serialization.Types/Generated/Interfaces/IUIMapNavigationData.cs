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

/// <summary>UIMapNavigationData, in Havana, Warsaw.</summary>
public interface IUIMapNavigationData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 ManualViewCenter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ManualViewRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NearestZoomRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PanSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseAutoView { get; set; }
}
