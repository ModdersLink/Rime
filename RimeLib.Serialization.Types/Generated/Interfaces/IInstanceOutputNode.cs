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

/// <summary>InstanceOutputNode, in Havana, Venice, Warsaw.</summary>
public interface IInstanceOutputNode : IUINodeData
{
	bool DestroyGraph { get; set; }
	int Id { get; set; }
	CtrRef<IUINodePort> In { get; set; }
}
