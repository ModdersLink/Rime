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

/// <summary>UIElementTextFieldEntityData, in Havana, Warsaw.</summary>
public interface IUIElementTextFieldEntityData : IUIElementEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AutoAdjustLeftPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AutoAdjustRightPadding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoAdjustWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIAutoScrollSettings> AutoScrollSettings { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 BackgroundTint { get; set; }
	/// <summary>In Havana.</summary>
	UIElementBlendType BlendType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyle { get; set; }
	/// <summary>In Havana.</summary>
	List<string> SchematicTextInputs { get; set; }
	/// <summary>In Havana.</summary>
	float ScrollSpeedMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementGenericStyle> Style { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementText Text { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseAutoScroll { get; set; }
}
