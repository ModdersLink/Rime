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

/// <summary>UIUnlockRequirementWidgetData, in Havana, Warsaw.</summary>
public interface IUIUnlockRequirementWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor ProgressionColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBFUIElement3SliceStatbarStyle> StatbarStyle { get; set; }
}
