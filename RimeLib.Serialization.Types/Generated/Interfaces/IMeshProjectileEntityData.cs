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

/// <summary>MeshProjectileEntityData, in Havana, Venice, Warsaw.</summary>
public interface IMeshProjectileEntityData : IProjectileEntityData
{
	bool ExtraDamping { get; set; }
	Vec3 InitialAngularVelocity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InstantAttachableTestDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InstantAttachableTestUnderReticule { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InstantAttachableVisualConvergenceDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InstantAttachableVisualConvergenceDuration { get; set; }
	bool IsAttachable { get; set; }
	float MaxAttachableInclination { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	CtrRef<IEffectBlueprint> TrailEffect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnspawnAfterDetonationDelay { get; set; }
}
