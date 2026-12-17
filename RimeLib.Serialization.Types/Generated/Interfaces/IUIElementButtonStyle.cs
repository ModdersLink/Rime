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

/// <summary>UIElementButtonStyle, in Havana, Warsaw.</summary>
public interface IUIElementButtonStyle : IUIElementStyle
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> DisabledFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor DisabledTextColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillDataDisabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillDataHovered { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillDataNormal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FillDataPressed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> HoveredFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor HoveredTextColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> NormalFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor NormalTextColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> PressedFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor PressedTextColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TextureId { get; set; }
}
