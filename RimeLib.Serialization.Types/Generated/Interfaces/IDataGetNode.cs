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

/// <summary>DataGetNode, in Havana, Venice, Warsaw.</summary>
public interface IDataGetNode : IUINodeData
{
	CtrRef<IUINodePort> In { get; set; }
	CtrRef<IUINodePort> Out { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIWidgetEventID WidgetEvent { get; set; }
}
