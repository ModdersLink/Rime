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

/// <summary>DataStepNode, in Venice, Warsaw.</summary>
public interface IDataStepNode : IUINodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUINodePort> In { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUINodePort> Out { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<float> Steps { get; set; }
}
