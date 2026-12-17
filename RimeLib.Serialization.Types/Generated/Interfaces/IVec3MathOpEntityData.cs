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

/// <summary>Vec3MathOpEntityData, in Venice.</summary>
public interface IVec3MathOpEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	IList<Vec3MathOp> Operators { get; set; }
	/// <summary>In Venice.</summary>
	Realm Realm { get; set; }
}
