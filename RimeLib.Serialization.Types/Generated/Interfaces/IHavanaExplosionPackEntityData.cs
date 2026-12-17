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

/// <summary>HavanaExplosionPackEntityData, in Havana.</summary>
public interface IHavanaExplosionPackEntityData : IExplosionPackEntityData, IGhostedProjectileEntityData
{
	/// <summary>In Havana.</summary>
	bool CanAttachToAttachedModelEntities { get; set; }
	/// <summary>In Havana.</summary>
	bool CanAttachToBangers { get; set; }
	/// <summary>In Havana.</summary>
	bool CanAttachToTrees { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new bool ForceProxyConvergence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new float ProxyConvergenceDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new float ProxyConvergenceDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new bool ProxyConvergenceInstantOnAttach { get; set; }
	/// <summary>In Havana.</summary>
	float StuntDriverDetonationDelay { get; set; }
}
