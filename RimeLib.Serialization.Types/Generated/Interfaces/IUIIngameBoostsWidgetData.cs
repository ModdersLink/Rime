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

/// <summary>UIIngameBoostsWidgetData, in Havana, Warsaw.</summary>
public interface IUIIngameBoostsWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ActiveBoostArrowColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ActiveBoostTextDefaultColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ActiveBoostTextHighlightColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor DefaultBoostArrowColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> FocusedFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementButtonStyle> MenuButtonStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> UnfocusedFill { get; set; }
}
