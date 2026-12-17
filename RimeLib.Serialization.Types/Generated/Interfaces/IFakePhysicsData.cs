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

/// <summary>FakePhysicsData, in Havana, Venice, Warsaw.</summary>
public interface IFakePhysicsData : IDataContainer
{
	CtrRef<IFakePhysicsData> ChildFakePhysics { get; set; }
	float EndDampening { get; set; }
	float GravityModifier { get; set; }
	float Mass { get; set; }
	float MaxSpeed { get; set; }
	float MinSpeed { get; set; }
	float StartDampening { get; set; }
	float StartSpeed { get; set; }
}
