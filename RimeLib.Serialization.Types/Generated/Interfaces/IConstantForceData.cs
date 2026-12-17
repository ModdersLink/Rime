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

/// <summary>ConstantForceData, in Havana, Venice, Warsaw.</summary>
public interface IConstantForceData : IEbxSerializable
{
	ForceCondition Condition { get; set; }
	SpaceType Space { get; set; }
	ForceType TypeOfForce { get; set; }
	Vec3 Value { get; set; }
}
