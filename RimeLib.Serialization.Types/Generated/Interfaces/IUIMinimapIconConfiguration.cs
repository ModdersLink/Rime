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

/// <summary>UIMinimapIconConfiguration, in Havana, Warsaw.</summary>
public interface IUIMinimapIconConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor BgCol { get; set; }
	/// <summary>In Havana.</summary>
	bool DimIconsAbove { get; set; }
	/// <summary>In Havana.</summary>
	bool DimIconsBelow { get; set; }
	/// <summary>In Havana.</summary>
	float MapIconMaxHeightThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float MapIconMinHeightThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float MapIconMinOpacity { get; set; }
	/// <summary>In Havana.</summary>
	float MapIconMinScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> SmallFont { get; set; }
}
