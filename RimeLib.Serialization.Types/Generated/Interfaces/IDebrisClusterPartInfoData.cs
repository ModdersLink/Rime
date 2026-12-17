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

/// <summary>DebrisClusterPartInfoData, in Havana, Venice, Warsaw.</summary>
public interface IDebrisClusterPartInfoData : IEbxSerializable
{
	Vec3 AngularVelocity { get; set; }
	bool InEffectWorldOnly { get; set; }
	Vec3 LinearVelocity { get; set; }
	int NumberOfChildren { get; set; }
	int PartIndex { get; set; }
	float SplitSpeedThreshold { get; set; }
	bool SyncContinous { get; set; }
	bool SyncRestPosition { get; set; }
}
