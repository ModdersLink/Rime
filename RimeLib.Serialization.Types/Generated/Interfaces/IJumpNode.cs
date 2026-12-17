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

/// <summary>JumpNode, in Havana, Venice, Warsaw.</summary>
public interface IJumpNode : IUINodeData
{
	CtrRef<IUINodePort> In { get; set; }
	CtrRef<IUINodeData> TargetNode { get; set; }
	CtrRef<IUINodePort> TargetPort { get; set; }
}
