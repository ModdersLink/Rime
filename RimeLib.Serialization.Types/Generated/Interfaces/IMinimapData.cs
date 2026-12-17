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

/// <summary>MinimapData, in Venice, Warsaw.</summary>
public interface IMinimapData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float AnchorPosHorizontal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AnchorPosVertical { get; set; }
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
	bool CenterOnCombatArea { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int InnerZoomFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int MaxZoomLevels { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OverlayAlpha { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 OverlayColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 Position { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool PositionFromPlayer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RotationFromPlayer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 Size { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int StartZoomLevel { get; set; }
}
