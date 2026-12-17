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

/// <summary>MissionObjectiveHudData, in Venice, Warsaw.</summary>
public interface IMissionObjectiveHudData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float CameraDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CameraFov { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CameraLookDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 CameraPosition { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CameraRotation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 HorizontalBoundaries { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 VerticalBoundaries { get; set; }
}
