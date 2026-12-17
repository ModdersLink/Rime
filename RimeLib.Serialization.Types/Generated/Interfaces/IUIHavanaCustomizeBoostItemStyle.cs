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

/// <summary>UIHavanaCustomizeBoostItemStyle, in Havana.</summary>
public interface IUIHavanaCustomizeBoostItemStyle : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BoostNameFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor BoostNameTextColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HighlightFillData { get; set; }
}
