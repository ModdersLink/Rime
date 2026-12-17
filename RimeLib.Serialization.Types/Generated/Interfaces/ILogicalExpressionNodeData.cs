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

/// <summary>LogicalExpressionNodeData, in Havana, Venice, Warsaw.</summary>
public interface ILogicalExpressionNodeData : IAudioGraphNodeData
{
	RefArray<ILogicalExpressionEntry> Inputs { get; set; }
	LogicalExpressionOperator Operator { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Reset { get; set; }
	IAudioGraphNodePort Trigger { get; set; }
}
