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

/// <summary>VisualEnvironmentEffectEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVisualEnvironmentEffectEntityData : IEffectEntityData
{
	Vec4 CullAngleCurve { get; set; }
	Vec4 CullDistanceCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FadeHudDuringEffect { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 FalloffAngleCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HideOccluded { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IgnoreDead { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IgnoreInShieldedEntry { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnoreOcclusionTestOnSeeThroughMaterials { get; set; }
	float Lifetime { get; set; }
	Vec4 LifetimeCurve { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RaycastWithDetailMesh { get; set; }
	bool SampleOnStartOnly { get; set; }
	CtrRef<IVisualEnvironmentBlueprint> VisualEnvironment { get; set; }
}
