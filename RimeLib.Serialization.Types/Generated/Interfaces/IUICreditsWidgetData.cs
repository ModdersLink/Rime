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

/// <summary>UICreditsWidgetData, in Havana, Warsaw.</summary>
public interface IUICreditsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> CreditsAssetPaths { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EmptyRowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExtraSpaceBetweenRows { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> HeaderFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeaderRowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> LeadsNameFontStyleLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> LeadsNameFontStyleRight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LeadsNameRowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> NameFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NameRowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScrollSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollSpeedMultiplierIncrement { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollSpeedMultiplierMax { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollSpeedMultiplierMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpaceBetweenColumns { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> TitleFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TitleRowHeight { get; set; }
}
