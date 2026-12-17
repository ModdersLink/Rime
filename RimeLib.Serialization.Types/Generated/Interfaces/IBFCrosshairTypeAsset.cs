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

/// <summary>BFCrosshairTypeAsset, in Havana, Warsaw.</summary>
public interface IBFCrosshairTypeAsset : ICrosshairTypeAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	string CrosshairTypeId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HideOnZoom { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowInHardcore { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ZoomInFadeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ZoomOutFadeTime { get; set; }
}
