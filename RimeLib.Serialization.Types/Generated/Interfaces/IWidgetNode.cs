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

/// <summary>WidgetNode, in Havana, Venice, Warsaw.</summary>
public interface IWidgetNode : IUINodeData
{
	bool AlwaysInFocus { get; set; }
	CtrRef<IUIDataBinding> DataBinding { get; set; }
	int FocusIndex { get; set; }
	WidgetHorisontalAlignment HorisontalAlign { get; set; }
	RefArray<IUINodePort> Inputs { get; set; }
	string InstanceName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsDisabled { get; set; }
	RefArray<IUINodePort> Outputs { get; set; }
	WidgetVerticalAlignment VerticalAlign { get; set; }
	CtrRef<IUIWidgetAsset> WidgetAsset { get; set; }
	List<IUIWidgetProperty> WidgetProperties { get; set; }
	int ZDepthLevel { get; set; }
}
