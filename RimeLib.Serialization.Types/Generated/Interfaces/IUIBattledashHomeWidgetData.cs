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

/// <summary>UIBattledashHomeWidgetData, in Warsaw.</summary>
public interface IUIBattledashHomeWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ListPaneWidget { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIWidgetBlueprint> ListboxData { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementTableStyle> TableStyle { get; set; }
}
