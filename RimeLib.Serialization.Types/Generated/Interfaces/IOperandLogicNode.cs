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

/// <summary>OperandLogicNode, in Venice, Warsaw.</summary>
public interface IOperandLogicNode : IUINodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUINodePort> False { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUINodePort> In { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	UILogicOperator Operator { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	double RightLiteralOperand { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUINodePort> True { get; set; }
}
