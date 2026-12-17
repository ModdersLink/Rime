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

/// <summary>DataSetNode, in Havana, Venice, Warsaw.</summary>
public interface IDataSetNode : IUINodeData
{
	bool ForceUpdate { get; set; }
	CtrRef<IUINodePort> In { get; set; }
	CtrRef<IUINodePort> Out { get; set; }
	string Param { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	DataSetParamType ParamType { get; set; }
	bool SetToEmptyString { get; set; }
}
