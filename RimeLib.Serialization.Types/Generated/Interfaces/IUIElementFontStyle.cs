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

/// <summary>UIElementFontStyle, in Havana, Warsaw.</summary>
public interface IUIElementFontStyle : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontDefinition> Hd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontDefinition> HdColorBlind { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontDefinition> Sd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontDefinition> SdColorBlind { get; set; }
}
