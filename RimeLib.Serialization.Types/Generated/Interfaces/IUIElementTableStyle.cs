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

/// <summary>UIElementTableStyle, in Havana, Warsaw.</summary>
public interface IUIElementTableStyle : IUIElementStyle
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> CellFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillCell { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillHeader { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillRowsBounds { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> HeaderFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeaderHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RowHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementScrollbarStyle> StyleScroll { get; set; }
}
