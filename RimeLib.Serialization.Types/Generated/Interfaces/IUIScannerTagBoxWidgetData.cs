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

/// <summary>UIScannerTagBoxWidgetData, in Havana.</summary>
public interface IUIScannerTagBoxWidgetData : IUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TagBoxTemplate { get; set; }
}
