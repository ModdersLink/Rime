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

/// <summary>RigidBodyConstraintData, in Venice.</summary>
public interface IRigidBodyConstraintData : IGameObjectData
{
	/// <summary>In Venice.</summary>
	float BreakThreshold { get; set; }
	/// <summary>In Venice.</summary>
	bool IsBreakable { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IRigidBodyData> ParentBody { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
