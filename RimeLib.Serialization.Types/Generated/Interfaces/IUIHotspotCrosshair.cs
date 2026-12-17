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

/// <summary>UIHotspotCrosshair, in Havana.</summary>
public interface IUIHotspotCrosshair : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float AnimationTime { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor CrosshairEndingColor { get; set; }
	/// <summary>In Havana.</summary>
	float CrosshairEndingScale { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor CrosshairMiddleColor { get; set; }
	/// <summary>In Havana.</summary>
	float CrosshairMiddleScale { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor CrosshairStartingColor { get; set; }
	/// <summary>In Havana.</summary>
	float CrosshairStartingScale { get; set; }
	/// <summary>In Havana.</summary>
	string CrosshairTextureId { get; set; }
	/// <summary>In Havana.</summary>
	float CrosshairTextureSize { get; set; }
}
