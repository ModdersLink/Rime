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

/// <summary>ComparisonLogicNode, in Havana, Venice, Warsaw.</summary>
public interface IComparisonLogicNode : IUINodeData
{
	CtrRef<IUINodePort> In { get; set; }
	RefArray<IUINodePort> Outputs { get; set; }
	bool SkipFractionals { get; set; }
}
