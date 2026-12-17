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

/// <summary>UIElementFillData, in Havana, Warsaw.</summary>
public interface IUIElementFillData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	float BackgroundAntiAliasingWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementBlendType BackgroundBlend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor BackgroundColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementGradient BackgroundGradient { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawBackground { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawOutline { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutlineAntiAliasingWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIElementBlendType OutlineBlend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor OutlineColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementGradient OutlineGradient { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementSlice9FillData> Slice9Fill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseBackgroundAntiAliasing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseBackgroundGradient { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseOutlineAntiAliasing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseOutlineGradient { get; set; }
}
