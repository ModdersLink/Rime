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

/// <summary>DynamicModelEntityData, in Havana, Venice, Warsaw.</summary>
public interface IDynamicModelEntityData : IDynamicGamePhysicsEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ClientSideOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint DestructiblePartCount { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	bool NoCollision { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IPartComponentData> Part { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeToLive { get; set; }
}
