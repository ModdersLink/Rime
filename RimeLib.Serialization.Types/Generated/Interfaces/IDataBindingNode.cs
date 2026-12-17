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

/// <summary>DataBindingNode, in Warsaw.</summary>
public interface IDataBindingNode : IUINodeData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIDataBinding> DataBinding { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUINodePort> In { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUINodePort> Out { get; set; }
	/// <summary>In Warsaw.</summary>
	UIWidgetEventID WidgetEvent { get; set; }
}
