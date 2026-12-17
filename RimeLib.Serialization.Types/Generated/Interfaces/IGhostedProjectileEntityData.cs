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

/// <summary>GhostedProjectileEntityData, in Havana, Warsaw.</summary>
public interface IGhostedProjectileEntityData : IMeshProjectileEntityData, IGameComponentEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ClientRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ClientRuntimeTransformationCount { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new RefArray<IGameObjectData> Components { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceProxyConvergence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyConvergenceDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyConvergenceDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ProxyConvergenceInstantOnAttach { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ServerRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ServerRuntimeTransformationCount { get; set; }
}
