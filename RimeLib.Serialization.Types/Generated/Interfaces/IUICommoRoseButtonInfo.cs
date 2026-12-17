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

/// <summary>UICommoRoseButtonInfo, in Havana, Warsaw.</summary>
public interface IUICommoRoseButtonInfo : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementAction> Action { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> ActiveFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementRect ActiveRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ButtonId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ButtonText { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ChatChannelType ChatChannel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ChatText { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconTextureId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> InactiveFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementRect InactiveRect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsSelectable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UICommoRoseTextAlignment TextAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseLocalRect { get; set; }
}
