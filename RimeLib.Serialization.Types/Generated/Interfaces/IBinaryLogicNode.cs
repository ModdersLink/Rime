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

/// <summary>BinaryLogicNode, in Havana, Venice, Warsaw.</summary>
public interface IBinaryLogicNode : IUINodeData
{
	CtrRef<IUINodePort> False { get; set; }
	CtrRef<IUINodePort> In { get; set; }
	CtrRef<IUINodePort> True { get; set; }
}
