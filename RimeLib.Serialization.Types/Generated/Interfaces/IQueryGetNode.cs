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

/// <summary>QueryGetNode, in Venice.</summary>
public interface IQueryGetNode : IUINodeData
{
	/// <summary>In Venice.</summary>
	IUIDataSourceInfo DataSource { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IUINodePort> In { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IUINodePort> Out { get; set; }
}
