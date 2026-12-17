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

/// <summary>UIDynamicGamertagWidgetData, in Havana, Warsaw.</summary>
public interface IUIDynamicGamertagWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFillData> BackgroundFill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 BackgroundMargin { get; set; }
}
