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

/// <summary>PlayerEntryComponentData, in Havana, Venice, Warsaw.</summary>
public interface IPlayerEntryComponentData : IEntryComponentData
{
	Vec3 AnimationAccelerationMultiplier { get; set; }
	CtrRef<IAntEnumeration> AntEntryEnumeration { get; set; }
	string AntEntryID { get; set; }
	AntEntryIdEnum AntEntryId { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 DriverShooting1pSoldierOffset { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DriverShootingAntEntryEnumeration { get; set; }
	/// <summary>In Venice.</summary>
	float ShieldedTransitionExitTime { get; set; }
}
