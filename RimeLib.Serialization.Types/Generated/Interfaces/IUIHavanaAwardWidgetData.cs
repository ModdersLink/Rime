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

/// <summary>UIHavanaAwardWidgetData, in Havana.</summary>
public interface IUIHavanaAwardWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Awards { get; set; }
}
