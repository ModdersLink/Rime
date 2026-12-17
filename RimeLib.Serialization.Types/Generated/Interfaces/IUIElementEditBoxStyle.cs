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

/// <summary>UIElementEditBoxStyle, in Havana, Warsaw.</summary>
public interface IUIElementEditBoxStyle : IUIElementStyle
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor BarColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BarOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BarThickness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillDataActive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillDataHovered { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillDataNormal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyleNormal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MarginBottom { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MarginLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MarginRight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MarginTop { get; set; }
}
