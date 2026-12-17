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

/// <summary>UIElementButtonEntityData, in Havana, Warsaw.</summary>
public interface IUIElementButtonEntityData : IUIElementEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTrigger> Action { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTrigger> ActionGotFocus { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementTrigger> ActionLostFocus { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string EnabledProperty { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIInputAction KeyboardShortcut { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> Style { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementText Text { get; set; }
	/// <summary>In Havana.</summary>
	float TextOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseAutoScroll { get; set; }
}
