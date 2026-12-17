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

/// <summary>HavanaExplosionEmitterEntityData, in Havana.</summary>
public interface IHavanaExplosionEmitterEntityData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Explosion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform LocalOffset { get; set; }
	/// <summary>In Havana.</summary>
	TeamId OwnedTeam { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
}
