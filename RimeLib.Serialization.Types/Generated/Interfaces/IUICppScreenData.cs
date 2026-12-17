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

/// <summary>UICppScreenData, in Havana, Warsaw.</summary>
public interface IUICppScreenData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	bool EatAllInput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FieldOfView { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FlashCompatibilityMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LayoutWithSafeZone { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ScaleUpAndKeepAspectRatio { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScreenLayoutHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScreenLayoutWidth { get; set; }
}
