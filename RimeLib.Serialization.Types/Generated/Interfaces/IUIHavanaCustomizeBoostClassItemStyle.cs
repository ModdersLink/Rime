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

/// <summary>UIHavanaCustomizeBoostClassItemStyle, in Havana.</summary>
public interface IUIHavanaCustomizeBoostClassItemStyle : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ActiveBoostNameFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ActiveBoostNameTextColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ActiveBoostTimeFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ActiveBoostTimeTextColor { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ClassIconColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ClassNameFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor ClassNameTextColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HighlightFillData { get; set; }
}
