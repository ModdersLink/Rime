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

/// <summary>BangerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IBangerEntityData : IDynamicGamePhysicsEntityData
{
	uint DestructiblePartCount { get; set; }
	CtrRef<IExplosionEntityData> Explosion { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	/// <summary>In Venice.</summary>
	List<float> Scales { get; set; }
	float TimeToLive { get; set; }
	bool UseVariableNetworkFrequency { get; set; }
}
