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

/// <summary>BoneFakePhysicsData, in Havana, Venice, Warsaw.</summary>
public interface IBoneFakePhysicsData : IDataContainer
{
	int BoneId { get; set; }
	string BoneName { get; set; }
	CtrRef<IFakePhysicsData> FakePhysics { get; set; }
}
