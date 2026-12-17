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

/// <summary>DataIncrementNode, in Venice, Warsaw.</summary>
public interface IDataIncrementNode : IUINodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUINodePort> In { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float IncrementSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Max { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Min { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUINodePort> Out { get; set; }
}
