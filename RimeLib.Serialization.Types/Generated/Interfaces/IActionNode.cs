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

/// <summary>ActionNode, in Havana, Venice, Warsaw.</summary>
public interface IActionNode : IUINodeData
{
	CtrRef<IAsset> ActionAsset { get; set; }
	int ActionKey { get; set; }
	bool AppendIncomingParams { get; set; }
	RefArray<IUINodePort> DataInputs { get; set; }
	CtrRef<IUINodePort> In { get; set; }
	CtrRef<IUINodePort> Out { get; set; }
	List<string> Params { get; set; }
}
